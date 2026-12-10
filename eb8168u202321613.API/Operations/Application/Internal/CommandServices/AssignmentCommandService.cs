using MySql.Data.MySqlClient;
using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Application.OutboundServices;
using FirstStudent.API.Operations.Application.Services;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Application.Patterns;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Application.Internal.CommandServices;

/// <summary>Registers assignments while enforcing family and capacity rules.</summary>
/// <param name="assignmentRepository">The assignment repository.</param>
/// <param name="studentRepository">The student repository.</param>
/// <param name="externalAssetsService">The external Assets service.</param>
/// <param name="unitOfWork">The persistence coordinator.</param>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public class AssignmentCommandService(
    IAssignmentRepository assignmentRepository,
    IStudentRepository studentRepository,
    IExternalAssetsService externalAssetsService,
    IUnitOfWork unitOfWork) : IAssignmentCommandService
{
    /// <inheritdoc />
    public async Task<Result<Assignment, CreateAssignmentError>> Handle(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.StudentId <= 0 || command.BusId <= 0)
            return Fail(CreateAssignmentError.InvalidIdentifier);

        try
        {
            return await unitOfWork.ExecuteSerializableAsync(
                ct => RegisterAsync(command, ct), cancellationToken);
        }
        catch (Exception exception) when (HasMySqlError(exception, 1062))
        {
            return Fail(CreateAssignmentError.StudentAlreadyAssigned);
        }
        catch (Exception exception) when (
            HasMySqlError(exception, 1213) || HasMySqlError(exception, 1205))
        {
            return Fail(CreateAssignmentError.ConcurrentAssignmentConflict);
        }
    }

    private async Task<Result<Assignment, CreateAssignmentError>> RegisterAsync(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken)
    {
        var totalSeats = await externalAssetsService.FetchBusCapacityAsync(
            command.BusId, cancellationToken);

        if (totalSeats is null)
            return Fail(CreateAssignmentError.BusNotFound);

        var student = await studentRepository.FindByIdAsync(
            command.StudentId, cancellationToken);

        if (student is null)
            return Fail(CreateAssignmentError.StudentNotFound);

        if (await assignmentRepository.ExistsByStudentIdAsync(
                command.StudentId, cancellationToken))
            return Fail(CreateAssignmentError.StudentAlreadyAssigned);

        if (await assignmentRepository.ExistsByParentIdInOtherBusAsync(
                student.ParentId, command.BusId, cancellationToken))
            return Fail(CreateAssignmentError.FamilyAssignedToOtherBus);

        var assignedStudents = await assignmentRepository.CountByBusIdAsync(
            command.BusId, cancellationToken);

        if (assignedStudents >= totalSeats.Value)
            return Fail(CreateAssignmentError.BusCapacityExceeded);

        var assignment = new Assignment(command.StudentId, command.BusId);

        await assignmentRepository.AddAsync(assignment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return new Result<Assignment, CreateAssignmentError>.Success(assignment);
    }

    private static Result<Assignment, CreateAssignmentError> Fail(
        CreateAssignmentError error) =>
        new Result<Assignment, CreateAssignmentError>.Failure(error);

    private static bool HasMySqlError(Exception exception, int number)
    {
        for (Exception? current = exception;
             current is not null;
             current = current.InnerException)
        {
            if (current is MySqlException mysql && mysql.Number == number)
                return true;
        }

        return false;
    }
}
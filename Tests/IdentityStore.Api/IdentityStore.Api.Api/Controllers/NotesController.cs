using IdentityStore.Api.Application.Notes;
using IdentityStore.Api.Application.Notes.CreateNote;
using IdentityStore.Api.Application.Notes.DeleteNote;
using IdentityStore.Api.Application.Notes.GetAllNotes;
using IdentityStore.Api.Application.Notes.GetMyNotes;
using IdentityStore.Api.Application.Notes.GetServerTime;
using IdentityStore.Api.Application.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: DefaultIntentManaged(Mode.Fully, Targets = Targets.Usings)]
[assembly: IntentTemplate("Intent.AspNetCore.Controllers.Controller", Version = "1.0")]

namespace IdentityStore.Api.Api.Controllers
{
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly ISender _mediator;

        public NotesController(ISender mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        /// <summary>
        /// Creates a note owned by the signed-in user (OwnerEmail from the current user, CreatedAt now).
        /// </summary>
        /// <response code="201">Successfully created.</response>
        /// <response code="400">One or more validation errors have occurred.</response>
        /// <response code="401">Unauthorized request.</response>
        /// <response code="403">Forbidden request.</response>
        [HttpPost("api/notes")]
        [Authorize]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Guid>> CreateNote(
            [FromBody] CreateNoteCommand command,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Created(string.Empty, result);
        }

        /// <summary>
        /// Deletes one of the signed-in user's notes.
        /// </summary>
        /// <response code="200">Successfully deleted.</response>
        /// <response code="400">One or more validation errors have occurred.</response>
        /// <response code="401">Unauthorized request.</response>
        /// <response code="403">Forbidden request.</response>
        /// <response code="404">One or more entities could not be found with the provided parameters.</response>
        [HttpDelete("api/notes/{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteNote([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            await _mediator.Send(new DeleteNoteCommand(id: id), cancellationToken);
            return Ok();
        }

        /// <summary>
        /// Every user's notes. Admin role only.
        /// </summary>
        /// <response code="200">Returns the specified List&lt;NoteDto&gt;.</response>
        /// <response code="401">Unauthorized request.</response>
        /// <response code="403">Forbidden request.</response>
        [HttpGet("api/admin/notes")]
        [Authorize(Roles = Permissions.RoleAdmin)]
        [ProducesResponseType(typeof(List<NoteDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<NoteDto>>> GetAllNotes(CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetAllNotesQuery(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// The signed-in user's notes, newest first.
        /// </summary>
        /// <response code="200">Returns the specified List&lt;NoteDto&gt;.</response>
        /// <response code="401">Unauthorized request.</response>
        /// <response code="403">Forbidden request.</response>
        [HttpGet("api/notes")]
        [Authorize]
        [ProducesResponseType(typeof(List<NoteDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<NoteDto>>> GetMyNotes(CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetMyNotesQuery(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Unsecured endpoint: the server's UTC time.
        /// </summary>
        /// <response code="200">Returns the specified DateTime.</response>
        [HttpGet("api/public/time")]
        [ProducesResponseType(typeof(DateTime), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DateTime>> GetServerTime(CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetServerTimeQuery(), cancellationToken);
            return Ok(result);
        }
    }
}
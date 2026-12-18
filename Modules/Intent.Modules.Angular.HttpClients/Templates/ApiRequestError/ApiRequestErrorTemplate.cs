using System;
using System.Collections.Generic;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.HttpClients.Templates.ApiRequestError
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class ApiRequestErrorTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return """
                import { HttpErrorResponse } from '@angular/common/http';
                import { Observable, throwError } from 'rxjs';

                /** An RFC 9457 problem details response, as ASP.NET Core returns for errors and validation failures. */
                export interface ProblemDetails {
                  type?: string;
                  title?: string;
                  status?: number;
                  detail?: string;
                  instance?: string;
                  /** Validation errors by field name. */
                  errors?: Record<string, string[]>;
                  [extension: string]: unknown;
                }

                /**
                 * A failed call through a service proxy: its status, the ProblemDetails body when the API returned one, and the
                 * validation errors by field. Its message is the problem's detail or title, so code that shows error.message keeps
                 * working.
                 */
                export class ApiRequestError extends Error {
                  constructor(
                    readonly status: number,
                    readonly problemDetails: ProblemDetails | null,
                    readonly response: HttpErrorResponse | null,
                    message: string) {
                    super(message);
                    this.name = 'ApiRequestError';
                  }

                  /** Validation errors by field name, empty when there are none. */
                  get fieldErrors(): Record<string, string[]> {
                    return this.problemDetails?.errors ?? {};
                  }

                  /** Every validation message, for a summary. */
                  get allErrors(): string[] {
                    return Object.values(this.fieldErrors).flat();
                  }

                  override toString(): string {
                    return this.message;
                  }
                }

                function isProblemDetails(body: unknown): body is ProblemDetails {
                  return !!body && typeof body === 'object' && ('title' in body || 'detail' in body || 'errors' in body || 'status' in body);
                }

                function parseBody(body: unknown): unknown {
                  if (typeof body !== 'string') {
                    return body;
                  }
                  try {
                    return JSON.parse(body);
                  } catch {
                    return body;
                  }
                }

                /** Maps a failed request to an ApiRequestError, for a proxy's catchError. */
                export function toApiRequestError(error: unknown): Observable<never> {
                  if (error instanceof ApiRequestError) {
                    return throwError(() => error);
                  }
                  if (!(error instanceof HttpErrorResponse)) {
                    const message = error instanceof Error ? error.message : 'The request failed.';
                    return throwError(() => new ApiRequestError(0, null, null, message));
                  }
                  const body = parseBody(error.error);
                  const problem = isProblemDetails(body) ? body : null;
                  const message = problem?.detail
                    || problem?.title
                    || (typeof body === 'string' && body ? body : null)
                    || (error.status === 0 ? 'The server could not be reached.' : `The request failed (${error.status} ${error.statusText}).`);
                  return throwError(() => new ApiRequestError(error.status, problem, error, message));
                }

                """;
        }
    }
}

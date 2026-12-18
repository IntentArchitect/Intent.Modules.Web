using System;
using System.Collections.Generic;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TypeScript.Templates.TypescriptTemplateStringInterpolation", Version = "1.0")]

namespace Intent.Modules.Angular.HttpClients.Templates.FileDownload
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class FileDownloadTemplate
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public override string TransformText()
        {
            return """
                import { HttpResponse } from '@angular/common/http';

                /**
                 * A downloaded file. The file name and content type come from the Content-Disposition and Content-Type headers;
                 * a cross-origin API must list Content-Disposition in Access-Control-Expose-Headers for the name to be readable.
                 */
                export interface FileDownload {
                  blob: Blob;
                  fileName: string | null;
                  contentType: string | null;
                }

                function fileNameFrom(contentDisposition: string | null): string | null {
                  if (!contentDisposition) {
                    return null;
                  }
                  const encoded = /filename\*\s*=\s*(?:UTF-8'')?([^;]+)/i.exec(contentDisposition);
                  if (encoded) {
                    try {
                      return decodeURIComponent(encoded[1].trim().replace(/^"|"$/g, ''));
                    } catch {
                      // fall back to the plain file name
                    }
                  }
                  const plain = /filename\s*=\s*("?)([^";]+)\1/i.exec(contentDisposition);
                  return plain ? plain[2].trim() : null;
                }

                /** Reads a blob response into a FileDownload. */
                export function toFileDownload(response: HttpResponse<Blob>): FileDownload {
                  const contentType = response.headers.get('Content-Type');
                  return {
                    blob: response.body ?? new Blob([], { type: contentType ?? undefined }),
                    fileName: fileNameFrom(response.headers.get('Content-Disposition')),
                    contentType
                  };
                }

                /** Saves a FileDownload in the browser, as the user's download. */
                export function saveFileDownload(file: FileDownload, fallbackName = 'download'): void {
                  const url = URL.createObjectURL(file.blob);
                  const link = document.createElement('a');
                  link.href = url;
                  link.download = file.fileName ?? fallbackName;
                  link.click();
                  URL.revokeObjectURL(url);
                }

                """;
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NovieTech.API.Controllers
{
    [ApiController]
    [Route("")]
    [AllowAnonymous]
    public class StatusController : ControllerBase
    {
        [HttpGet("status")]
        [HttpGet("")]
        public ContentResult GetStatus()
        {
            var html = @"<!DOCTYPE html>
            <html lang=""en"">
            <head>
                <meta charset=""UTF-8"" />
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
                <title>API Status</title>
                <style>
                    body {
                        margin: 0;
                        padding: 0;
                        min-height: 100vh;
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                        background: linear-gradient(135deg, #2E8B78, #48B792);
                        color: #fff;
                    }

                    .card {
                        background: rgba(255, 255, 255, 0.08);
                        border: 1px solid rgba(255, 255, 255, 0.18);
                        border-radius: 22px;
                        box-shadow: 0 20px 60px rgba(0, 0, 0, 0.18);
                        padding: 40px;
                        max-width: 520px;
                        text-align: center;
                        backdrop-filter: blur(12px);
                    }

                    .status-icon {
                        width: 120px;
                        height: 120px;
                        margin: 0 auto 28px;
                    }

                    .status-icon svg {
                        width: 100%;
                        height: 100%;
                    }

                    .status-icon .ring {
                        stroke: rgba(255, 255, 255, 0.25);
                        stroke-width: 10;
                        fill: none;
                    }

                    .status-icon .pulse {
                        stroke: #fff;
                        stroke-width: 10;
                        fill: none;
                        stroke-linecap: round;
                        animation: dash 1.5s ease-in-out infinite;
                    }

                    .status-text {
                        margin: 0;
                        font-size: 2rem;
                        letter-spacing: 0.02em;
                    }

                    .status-subtitle {
                        margin: 14px 0 0;
                        font-size: 1rem;
                        color: rgba(255, 255, 255, 0.78);
                    }

                    @keyframes dash {
                        0% {
                            stroke-dasharray: 1, 260;
                            stroke-dashoffset: 0;
                        }
                        50% {
                            stroke-dasharray: 130, 130;
                            stroke-dashoffset: -30;
                        }
                        100% {
                            stroke-dasharray: 1, 260;
                            stroke-dashoffset: -260;
                        }
                    }
                </style>
            </head>
            <body>
                <div class=""card"">
                    <div class=""status-icon"">
                        <svg viewBox=""0 0 120 120"" xmlns=""http://www.w3.org/2000/svg"">
                            <circle class=""ring"" cx=""60"" cy=""60"" r=""52"" />
                            <circle class=""pulse"" cx=""60"" cy=""60"" r=""52"" />
                            <circle cx=""60"" cy=""60"" r=""28"" fill=""#48B792"" opacity=""0.95"" />
                            <path d=""M42 60l10 10 24-24""
                                  stroke=""#fff""
                                  stroke-width=""8""
                                  fill=""none""
                                  stroke-linecap=""round""
                                  stroke-linejoin=""round"" />
                        </svg>
                    </div>

                    <h1 class=""status-text"">API is running</h1>
                    <p class=""status-subtitle"">
                        The backend API is operational and ready to accept requests.
                    </p>
                </div>
            </body>
            </html>";

            return Content(html, "text/html");
        }
    }
}

using System.Globalization;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// A log line as the family's sinks write it: the message rendered through <c>{Message:lj}</c>, as the
/// demo's file and its F12 window render it, so that a template's own quotes are the only ones.
/// </summary>
/// <remarks>
/// <see cref="LogEvent.RenderMessage(IFormatProvider)"/> is never the reading: it quotes every string
/// itself, and would print a hand-quoted one as <c>path=""…""</c>.
/// </remarks>
internal static class FamilySink
{
    private static readonly MessageTemplateTextFormatter Formatter = new("{Message:lj}", CultureInfo.InvariantCulture);

    public static string Render(LogEvent e)
    {
        using StringWriter writer = new(CultureInfo.InvariantCulture);
        Formatter.Format(e, writer);
        return writer.ToString();
    }

    /// <summary>A sink that keeps every event it is given. Not disposable: the logger disposes its sinks.</summary>
    internal sealed class Capture : ILogEventSink
    {
        private readonly Lock _gate = new();
        private readonly List<LogEvent> _events = [];

        public void Emit(LogEvent logEvent)
        {
            lock (_gate)
            {
                _events.Add(logEvent);
            }
        }

        public IReadOnlyList<LogEvent> Events()
        {
            lock (_gate)
            {
                return [.. _events];
            }
        }
    }
}

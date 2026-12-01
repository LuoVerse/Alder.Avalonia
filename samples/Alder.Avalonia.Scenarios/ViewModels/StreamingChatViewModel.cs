using System.Collections.ObjectModel;
using System.Windows.Input;
using Alder.NativeMarkdown.Core.Streaming;
using Alder.NativeMarkdown.UI.Transcript;

namespace AlderScenarioApp.ViewModels;

public sealed class StreamingChatViewModel : ViewModel
{
    private readonly string[] chunks = ["The build finished. ", "All **three checks** passed. ", "Ready for review."];
    private StreamingDocument? reply;
    private int next;

    public StreamingChatViewModel() => Feed = new SampleCommand(ReceiveChunk);

    public ObservableCollection<TranscriptEntry> Messages { get; } = [];
    public ICommand Feed { get; }

    private void ReceiveChunk()
    {
        if (reply is null)
        {
            reply = new StreamingDocument();
            Messages.Add(new MarkdownEntry(reply));
            next = 0;
        }
        reply.Append(chunks[next++]);
        if (next == chunks.Length)
        {
            reply.Complete();
            reply = null;
        }
    }
}

 // ✅ Webhook Payload Models
    public class WhatsAppWebhookPayload
    {
        public List<Entry> Entry { get; set; } = new();
    }

    public class Entry
    {
        public List<Change> Changes { get; set; } = new();
    }

    public class Change
    {
        public Value Value { get; set; } = new();
    }

    public class Value
    {
        public List<Message> Messages { get; set; } = new();
    }

    public class Message
    {
        public string From { get; set; } = "";
        public string Type { get; set; } = "";
        public TextMessage? Text { get; set; }
        public Interactive? Interactive { get; set; }
    }

    public class TextMessage
    {
        public string Body { get; set; } = "";
    }

    public class Interactive
    {
        public ButtonReply? ButtonReply { get; set; }
    }

    public class ButtonReply
    {
        public string Id { get; set; } = "";
    }

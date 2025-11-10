namespace BlogPlatform.Contracts.Events;

public record CommentCreatedEvent(
    int CommentId,
    string CommentContent,
    int PostId,
    string PostTitle,
    int AuthorId,
    string AuthorEmail,
    DateTime CreatedAt);

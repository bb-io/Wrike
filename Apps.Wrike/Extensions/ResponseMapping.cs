namespace Apps.Wrike.Extensions;

internal static class ResponseMapping
{
    public static ApprovalDecisionResponse ToResponse(this ApprovalDecisionDto dto) => new()
    {
        ApproverId = dto.ApproverId,
        Status = dto.Status,
        Comment = dto.Comment,
        UpdatedDate = dto.UpdatedDate
    };

    public static ApprovalResponse ToResponse(this ApprovalDto dto) => new()
    {
        ApprovalId = dto.ApprovalId,
        Title = dto.Title,
        Description = dto.Description,
        Status = dto.Status,
        TaskId = dto.TaskId,
        DueDate = dto.DueDate,
        AttachmentIds = dto.AttachmentIds,
        Decisions = dto.Decisions?.ConvertAll(x => x.ToResponse()) ?? []
    };

    public static AttachmentResponse ToResponse(this AttachmentDto dto) => new()
    {
        AttachmentId = dto.AttachmentId,
        Name = dto.Name,
        ContentType = dto.ContentType,
        Size = dto.Size,
        Type = dto.Type,
        Url = dto.Url
    };

    public static BatchResponse ToResponse(this JobDto job) => new()
    {
        JobId = job.JobId,
        Status = job.Status,
        ErrorMessage = job.ErrorMessage,
        ProgressPercent = job.ProgressPercent,
        ResultJson = job.Result == null ? null : JsonConvert.SerializeObject(job.Result)
    };

    public static CommentResponse ToResponse(this CommentDto dto) => new()
    {
        CommentId = dto.CommentId,
        Text = dto.Text,
        AuthorId = dto.AuthorId,
        CreatedDate = dto.CreatedDate
    };

    public static ContactResponse ToResponse(this ContactDto dto) => new()
    {
        UserId = dto.UserId,
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        PrimaryEmail = dto.PrimaryEmail,
        Type = dto.Type
    };

    public static FieldValueResponse ToResponse(this FieldValueDto dto) => new()
    {
        CustomFieldId = dto.CustomFieldId,
        Value = dto.Value
    };

    public static FolderResponse ToResponse(this FolderDto dto) => new()
    {
        FolderId = dto.FolderId,
        Title = dto.Title,
        ChildIds = dto.ChildIds
    };

    public static FormFieldResponse ToResponse(this FormFieldDto dto) => new()
    {
        FieldId = dto.FieldId,
        Title = dto.Title,
        Type = dto.Type,
        Mandatory = dto.Mandatory,
        HelperText = dto.HelperText,
        Items = dto.Items?.ConvertAll(x => x.ToResponse()) ?? []
    };

    public static FormItemResponse ToResponse(this FormItemDto dto) => new()
    {
        ItemId = dto.ItemId,
        Title = dto.Title
    };

    public static FormPageResponse ToResponse(this FormPageDto dto) => new()
    {
        PageId = dto.PageId,
        Title = dto.Title,
        Fields = dto.Fields?.ConvertAll(x => x.ToResponse()) ?? []
    };

    public static FormSubmitResponse ToResponse(this FormSubmitDto dto) => new()
    {
        RequestFormId = dto.RequestFormId,
        TaskId = dto.TaskId,
        ProjectId = dto.ProjectId
    };

    public static GroupResponse ToResponse(this GroupDto dto) => new()
    {
        GroupId = dto.GroupId,
        Title = dto.Title,
        MemberIds = dto.MemberIds
    };

    public static MetadataResponse ToResponse(this MetadataDto dto) => new()
    {
        Key = dto.Key,
        Value = dto.Value
    };

    public static RequestFormResponse ToResponse(this RequestFormDto dto) => new()
    {
        RequestFormId = dto.RequestFormId,
        Title = dto.Title,
        Description = dto.Description,
        Pages = dto.Pages?.ConvertAll(x => x.ToResponse()) ?? []
    };

    public static SpaceResponse ToResponse(this SpaceDto dto) => new()
    {
        SpaceId = dto.SpaceId,
        Title = dto.Title,
        Description = dto.Description,
        Archived = dto.Archived
    };

    public static StatusResponse ToResponse(this StatusDto dto) => new()
    {
        CustomStatusId = dto.CustomStatusId,
        Name = dto.Name,
        Group = dto.Group,
        Hidden = dto.Hidden
    };

    public static TaskDatesResponse ToResponse(this TaskDatesDto dto) => new()
    {
        Type = dto.Type,
        Start = dto.Start,
        Due = dto.Due,
        Duration = dto.Duration
    };

    public static TaskEventResponse ToResponse(this TaskEventDto dto, string? deliveryId) => new()
    {
        TaskId = dto.TaskId,
        WebhookId = dto.WebhookId,
        EventType = dto.EventType,
        EventAuthorId = dto.EventAuthorId,
        LastUpdatedDate = dto.LastUpdatedDate,
        Status = dto.Status,
        OldStatus = dto.OldStatus,
        CustomStatusId = dto.CustomStatusId,
        OldCustomStatusId = dto.OldCustomStatusId,
        CustomFieldId = dto.CustomFieldId,
        Value = dto.Value,
        OldValue = dto.OldValue,
        DeliveryId = deliveryId
    };

    public static TaskResponse ToResponse(this TaskDto dto) => new()
    {
        TaskId = dto.TaskId,
        Title = dto.Title,
        Description = dto.Description,
        Status = dto.Status,
        CustomStatusId = dto.CustomStatusId,
        Permalink = dto.Permalink,
        ParentIds = dto.ParentIds,
        SuperTaskIds = dto.SuperTaskIds,
        SubTaskIds = dto.SubTaskIds,
        ResponsibleIds = dto.ResponsibleIds,
        CustomFields = dto.CustomFields?.ConvertAll(x => x.ToResponse()) ?? [],
        Metadata = dto.Metadata?.ConvertAll(x => x.ToResponse()) ?? [],
        Dates = dto.Dates?.ToResponse(),
        CreatedDate = dto.CreatedDate,
        UpdatedDate = dto.UpdatedDate
    };

    public static TimelogResponse ToResponse(this TimelogDto dto) => new()
    {
        TimelogId = dto.TimelogId,
        TaskId = dto.TaskId,
        UserId = dto.UserId,
        Hours = dto.Hours,
        TrackedDate = dto.TrackedDate,
        Comment = dto.Comment
    };

    public static UrlResponse ToResponse(this UrlDto dto) => new()
    {
        Url = dto.Url
    };

    public static WorkflowResponse ToResponse(this WorkflowDto dto) => new()
    {
        WorkflowId = dto.WorkflowId,
        Name = dto.Name,
        CustomStatuses = dto.CustomStatuses?.ConvertAll(x => x.ToResponse()) ?? []
    };
}

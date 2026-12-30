# Blackbird.io Wrike

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

Wrike is a work management platform for planning, tracking and approving work across teams. Use this app to create and update tasks, track localization work with custom fields and statuses, exchange attachments and comments, request approvals, log time, submit request forms and start workflows when tasks are created or change in a Wrike space.

## Before setting up

Before you can connect you need to make sure that:

- You have a Wrike account with access to the spaces, folders and tasks you want to automate. Approvals, custom fields, request forms and time tracking depend on your Wrike plan.
- You have registered an OAuth 2.0 application in the [Wrike App Console](https://www.wrike.com/appconsole.htm?#/api). Add `https://bridge.blackbird.io/api/AuthorizationCode` as its redirect URI and copy the **Client ID** and **Client secret**.
- For the **Work management and administration** permissions you need Wrike administrator rights. Users without them should select **Work management**.

## Connecting

1. Navigate to **Apps** and search for **Wrike**.
2. Click **Add Connection**.
3. Name your connection for future reference, e.g. 'My Wrike connection'.
4. Fill in the **Client ID** and **Client Secret** of your Wrike OAuth application.
5. Select the **Wrike host** of your account's data center: `www.wrike.com` (US), `app-eu.wrike.com` (EU) or `app-us2.wrike.com` (US2). It must match the host Wrike returns during authorization.
6. Select the **Permissions**:
   - **Work management and administration** requests `wsReadWrite`, `amReadWriteUser` and `amReadWriteGroup`. It is required for the user and group actions.
   - **Work management** requests only `wsReadWrite`.
7. Click **Authorize connection** and sign in to Wrike in the window that opens.
8. Confirm that the connection has appeared and the status is **Connected**.

## Actions

### Tasks

- **Search tasks** finds tasks in a folder, a space or across the account, optionally filtered by title. Returns up to 1,000 tasks by default; set **Maximum results** for more (up to 10,000).
- **Get task** returns a task with its description, dates, custom fields and metadata.
- **Create task** creates a task in a folder or project.
- **Create subtask** creates a task under a parent task.
- **Update task** changes only the fields you fill in. Use either **Status** or **Custom status ID**, not both.
- **Delete task** deletes a task.
- **Update tasks in bulk** applies the same custom status, assignee change or custom field values to up to 100 tasks.

### Custom fields

Select a **Task ID** and a **Custom field ID**, or map them from an earlier step. **Space ID** is optional and narrows both dropdowns. The field picker shows compatible fields and excludes archived fields. Updates and clears also exclude read-only fields.

Each **Get** action returns the **Custom field ID** and the value shown below. An unset field returns an empty list for multiple selections or people, and no value for other types. **Update** and **Clear** actions return no data.

| Actions | Update input | Get output |
| --- | --- | --- |
| **Get text custom field** and **Update text custom field** | **Value** as text | **Value** as text |
| **Get number custom field** and **Update number custom field** | **Value** as a number, currency amount or percentage | **Value** as a number |
| **Get date custom field** and **Update date custom field** | **Value** as a date or a date and time in UTC | **Value** as a date and time |
| **Get checkbox custom field** and **Update checkbox custom field** | **Value** as true or false | **Value** as true or false |
| **Get single-select custom field** and **Update single-select custom field** | **Value** from the field's options | **Value** as the selected name |
| **Get multi-select custom field** and **Update multi-select custom field** | **Values** as a list of option names | **Selected values** as a list of names |
| **Get people custom field** and **Update people custom field** | **User IDs** as a list of users | **User IDs** and **User names** in matching order |

Number and date getters also read calculated fields. For single-select and multi-select fields, search the options or map exact names. For example, map **Selected values** from a language field directly to a loop.

Multi-select and people updates replace all selections by default. Turn on **Add on update** to keep existing selections and add new ones without duplicates. This reads the current value before saving, so avoid simultaneous updates to the same field.

**Clear task custom field** removes one value from the selected task. It keeps the definition and other task fields intact.

When upgrading from 1.0.5, replace **Update task custom field** with the matching typed action. Use **Get task** afterward if another step needs the full task. The field picker replaces **Search custom fields** for selecting a field. To retrieve all definitions in a workflow, use **Send request** with `GET customfields` or `GET spaces/{spaceId}/customfields`.

### Attachments

- **Search attachments** returns the attachments of a task.
- **Upload attachment** attaches a file to a task.
- **Download attachment** downloads a file stored in Wrike. Attachments from external storage (Google Drive, Dropbox, etc.) are not supported.
- **Delete attachment** deletes an attachment.

### Comments

- **Search comments**, **Create comment**, **Update comment** and **Delete comment** manage the comments of a task.

### Approvals

- **Search approvals** and **Get approval** return task approvals and their decisions.
- **Create approval** creates an approval on a task. Without approvers it is created as a draft.
- **Update approval** changes the description and due date of an approval, or adds and removes approvers and attachments.
- **Cancel approval** cancels an approval.

### Timelogs

- **Search timelogs**, **Create timelog**, **Update timelog** and **Delete timelog** manage the time tracked on a task.

### Request forms

- **Search request forms** and **Get request form** return the request forms of a space and their questions.
- **Submit request form** submits a request form with the answers provided as JSON.
- **Create prefilled form URL** returns a link to a request form with the answers already filled in.

### Discovery

- **Search spaces**, **Search folders**, **Search workflows** and **Search users** return the spaces, folders, workflows and users you can access.

### Administration

These actions require the **Work management and administration** permissions.

- **Search groups**, **Create group**, **Update group** and **Delete group** manage user groups.
- **Get user** returns a user's profile.
- **Update user active status** activates or deactivates a user.

### Batches

- **Submit batch** submits up to 100 `TaskCreate` or `FolderCreate` operations as one asynchronous job and returns its job ID.
- **Get batch result** returns the current state and the per-operation results of a job.
- **Wait for batch** checks the job every 5 seconds for up to a minute and returns its state.

### Requests

- **Send request** sends a request to any Wrike API v4 endpoint on the connected host. Use it for endpoints without a dedicated action.

## Events

- **On task created** triggers when a task is created in the selected space.
- **On task status changed** triggers when the status of a task in the selected space changes. Optionally select a workflow and **Target status ID** to match the new status. Set both **Custom field ID** and **Custom field value** to match the text or selected option.
- **On task custom field changed** triggers when a custom field of a task in the selected space changes. Select a **Custom field ID** to trigger only for that field.

Select a **Space ID** for every event. Each matching task in a Wrike notification starts its own flight. Wrike delivers events at least once, so use the **Delivery ID** output to detect duplicates. Mass actions and imports in Wrike do not send events.

## Limitations

- Rate-limited (HTTP 429) reads are retried automatically; writes are not. If a write fails with an unclear result, check Wrike before running it again. Wrike allows 400 requests per minute per user. See [Wrike API errors](https://developers.wrike.com/docs/errors-api-reference-v4).
- Wrike suspends a webhook after failed deliveries. If an event stops triggering, unpublish and publish the bird again.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->

# Umami Monitoring

PAP uses Umami for optional privacy-conscious usage analytics. The Umami
script is loaded only when both `Umami:BaseUrl` and `Umami:WebsiteId` are
configured. The same values can be supplied through `UMAMIBASEURL` and
`UMAMIWEBSITEID`.

## Event Naming

Custom events use the `pap_` prefix and stable snake-case payload keys.

| Event | Payload |
| --- | --- |
| `pap_external_link_click` | `target`, `project_id_hash` |
| `pap_navigation_menu_open` | none |
| `pap_profile_click` | none |
| `pap_logout_click` | none |
| `pap_project_detail_view` | `project_id_hash` |
| `pap_project_index_view` | `filter` |
| `pap_home_quick_jump_click` | `quick_jump_type` |
| `pap_request_create_click` | `request_type` |
| `pap_committee_index_view` | `filter` |
| `pap_committee_detail_view` | `project_id_hash` |
| `pap_committee_chat_send` | `project_id_hash`, `mention_count` |
| `pap_project_action_click` | `project_id_hash`, `action_type` |
| `pap_formatted_text_open` | `field`, `project_id_hash` |

The normal Umami pageview tracking remains enabled. The two index view events
are intentional additional business events and include the selected filter.
They do not replace the normal pageviews.

## Payload Values

`pap_external_link_click.target` is one of `gitlab`, `redcap`, or
`redcap_service_request`.

`pap_home_quick_jump_click.quick_jump_type` is one of `create_request`,
`assigned_projects`, `assigned_votes`, `my_projects`, or `my_votes`.

`pap_request_create_click.request_type` is one of `data`, `samples`, or
`data_and_samples`.

`pap_project_index_view.filter` and `pap_committee_index_view.filter` are one
of `all`, `assigned`, or `my`.

`pap_project_action_click.action_type` contains the existing project trigger
name, for example `BeginReview`, `Accept`, `Reject`, `BeginVote`, `Reopen`,
`ChangedNeeded`, `Close`, `Complete`, or `CurrentCommitteeVote`. It also
contains stable names for navigation actions such as `AssignCoordinators`,
`AssignCommitteeMembers`, `ViewProjectDetails`, and `SendReminder`.

`pap_formatted_text_open.field` is `project_description` or `data_description`.
The event is sent when a user opens the dialog with the formatted text of an
interface description (button "Text formatiert anzeigen"); the button appears
only for descriptions that contain HTML.

## Identifier Protection

Project identifiers are never sent to Umami in clear text. The server hashes
the internal project ID with the existing `IntHasher`. It uses the configured
`Hashing:Salt` and emits a deterministic 12-character hash as
`project_id_hash`.

The hash is deterministic within the installation, so interactions with the
same project can be grouped in Umami without exposing the project ID or
official project number. Usernames, e-mail addresses, internal database IDs, URLs, and chat
content are not sent.

## Client Integration

`PAPWeb/wwwroot/js/site.js` exposes `PAPAnalytics.track`. It is a no-op when
Umami is not configured, so the application remains fully functional without
analytics. Declarative `data-pap-event` attributes are used for ordinary
links and buttons. Events that require a result, such as chat submission, are
sent only after the operation succeeds.

## Validation

To verify the integration in a configured environment:

1. Open the browser developer tools and inspect requests to the Umami endpoint.
2. Confirm that the request contains the expected `pap_` event name.
3. Confirm that project payloads contain only `project_id_hash`.
4. Check the custom event reports and filters in the Umami dashboard.

// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PAP.Resources;

namespace PAP.Web.Extensions
{
    /// <summary>
    /// Allows setting messages in the controller.
    ///
    /// Derived from:
    /// http://carriekendall.me/blog/1/a-better-aspnet-mvc-notification-system/.
    /// </summary>
    public static class NotificationExtension
    {
        private static readonly IDictionary<string, string> NotificationKey = new Dictionary<string, string>
        {
            { "alert",      "ProjectRequest_Core.Notifications.Alert" },
            { "warning",    "ProjectRequest_Core.Notifications.Warning" },
            { "info",       "ProjectRequest_Core.Notifications.Info" },
            { "success",    "ProjectRequest_Core.Notifications.Success" }
        };

        public static void AddNotification(this Controller controller, string message, string notificationType)
        {
            var notificationKey = GetNotificationKeyByType(notificationType);

            if (controller.TempData[notificationKey] is not List<string> messages)
            {
                controller.TempData[notificationKey] = new List<string>() { message };
            }
            else
            {
                messages.Add(message);
            }
        }

        public static IEnumerable<string>? GetNotifications(this IHtmlHelper htmlHelper, string notificationType)
        {
            var notificationKey = GetNotificationKeyByType(notificationType);
            return htmlHelper.ViewContext.TempData[notificationKey] as IEnumerable<string>;
        }

        private static string GetNotificationKeyByType(string notificationType)
        {
            try
            {
                return NotificationKey[notificationType];
            }
            catch (IndexOutOfRangeException e)
            {
                var exception = new ArgumentException(Resource.ResourceManager.GetString("NotificationExtension_GetNotificationKeyByType_Key_is_invalid"), nameof(notificationType), e);
                throw exception;
            }
        }
    }

    /// <summary>
    /// The notification types used by Notification Extension.
    /// </summary>
    public static class NotificationType
    {
        public const string Alert = "alert";
        public const string Warning = "warning";
        public const string Success = "success";
        public const string Info = "info";
    }
}
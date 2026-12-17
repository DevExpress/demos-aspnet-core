using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.Chat;
using DevExtreme.NETCore.Demos.Models.SampleData;
using DevExtreme.NETCore.Demos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ChatController : Controller {
        #region Overview
        [HttpGet]
        public ActionResult Overview() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
                SupportAgent = SampleData.SupportAgent,
                Messages = SampleData.Messages,
            });
        }
        #endregion

        #region AIAndChatbotIntegration
        [HttpGet]
        public ActionResult AIAndChatbotIntegration() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
            });
        }
        #endregion

        #region MessageStreaming
        [HttpGet]
        public ActionResult MessageStreaming() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
            });
        }
        #endregion

        #region Customization
        [HttpGet]
        public ActionResult Customization() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
                SupportAgent = SampleData.SupportAgent,
                Messages = SampleData.Messages,
            });
        }
        #endregion

        #region MessageEditing
        private List<Message> GetPreparedMessages() {
            var initialMessages = SampleData.Messages.ToList();
            var messages = initialMessages
                .Select(message => new Message {
                    Id = Guid.NewGuid().ToString(),
                    Timestamp = message.Timestamp,
                    Author = message.Author,
                    Text = message.Text,
                    IsDeleted = message.IsDeleted,
                    IsEdited = message.IsEdited
                })
                .Take(initialMessages.Count - 2)
                .ToList();

            messages.Insert(3, new Message {
                Id = Guid.NewGuid().ToString(),
                Timestamp = initialMessages[1].Timestamp,
                Author = SampleData.CurrentUser,
                IsDeleted = true
            });

            messages[4].IsEdited = true;

            return messages;
        }
        [HttpGet]
        public ActionResult MessageEditing() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
                Messages = GetPreparedMessages(),
            });
        }
        #endregion

        #region Customization
        [HttpGet]
        public ActionResult FileAttachments() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
                SupportAgent = SampleData.SupportAgent,
                Messages = SampleData.MessagesWithAttachments,
            });
        }
        #endregion

        #region PromptSuggestions
        [HttpGet]
        public ActionResult PromptSuggestions() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
            });
        }
        #endregion

        #region PageLevelAIAssistant
        [HttpGet]
        public ActionResult PageLevelAIAssistant() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
                Employee = SampleData.PageLevelAIAssistantEmployee,
                Tasks = SampleData.PageLevelAIAssistantTasks,
            });
        }
        #endregion

        #region ToolCallVisualization
        [HttpGet]
        public ActionResult ToolCallVisualization() {
            return View(new ChatViewModel {
                CurrentUser = SampleData.CurrentUser,
            });
        }
        #endregion
    }
}

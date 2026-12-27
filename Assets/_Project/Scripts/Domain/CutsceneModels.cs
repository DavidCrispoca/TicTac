using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class CutsceneLine
    {
        public string SpeakerName { get; }
        public CutsceneSpeakerRole Role { get; }
        public string Text { get; }
        public string VoiceResourcePath { get; }
        public string PreSfxResourcePath { get; }
        public string PostSfxResourcePath { get; }
        public float PauseAfterSeconds { get; }

        public CutsceneLine(
            string speakerName,
            CutsceneSpeakerRole role,
            string text,
            string voiceResourcePath,
            string preSfxResourcePath = null,
            string postSfxResourcePath = null,
            float pauseAfterSeconds = 0.65f)
        {
            SpeakerName = speakerName ?? string.Empty;
            Role = role;
            Text = text ?? string.Empty;
            VoiceResourcePath = voiceResourcePath ?? string.Empty;
            PreSfxResourcePath = preSfxResourcePath;
            PostSfxResourcePath = postSfxResourcePath;
            PauseAfterSeconds = pauseAfterSeconds < 0.1f ? 0.1f : pauseAfterSeconds;
        }
    }

    public sealed class CutsceneDefinition
    {
        public string Id { get; }
        public string ChapterEyebrow { get; }
        public string Title { get; }
        public string SceneDescription { get; }
        public string BackgroundResourcePath { get; }
        public string AmbientResourcePath { get; }
        public IReadOnlyList<CutsceneLine> Lines { get; }
        public float StartTickBpm { get; }
        public float EndTickBpm { get; }
        public string PhoneClockTime { get; }
        public string ChatHeaderTitle { get; }

        public CutsceneDefinition(
            string id,
            string chapterEyebrow,
            string title,
            string sceneDescription,
            string backgroundResourcePath,
            string ambientResourcePath,
            IReadOnlyList<CutsceneLine> lines,
            float startTickBpm = 52f,
            float endTickBpm = 68f,
            string phoneClockTime = "01:15 a.m.",
            string chatHeaderTitle = "Mensajes")
        {
            Id = id ?? string.Empty;
            ChapterEyebrow = chapterEyebrow ?? string.Empty;
            Title = title ?? string.Empty;
            SceneDescription = sceneDescription ?? string.Empty;
            BackgroundResourcePath = backgroundResourcePath ?? string.Empty;
            AmbientResourcePath = ambientResourcePath ?? string.Empty;
            Lines = lines ?? Array.Empty<CutsceneLine>();
            StartTickBpm = startTickBpm;
            EndTickBpm = endTickBpm;
            PhoneClockTime = string.IsNullOrWhiteSpace(phoneClockTime) ? "01:15 a.m." : phoneClockTime;
            ChatHeaderTitle = string.IsNullOrWhiteSpace(chatHeaderTitle) ? "Mensajes" : chatHeaderTitle;
        }
    }
}

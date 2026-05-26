namespace practice_19_5_2026
{
    internal class WhisperTranscriber
    {
        private object whisperPath;
        private object whisperModelPath;

        public WhisperTranscriber(object whisperPath, object whisperModelPath)
        {
            this.whisperPath = whisperPath;
            this.whisperModelPath = whisperModelPath;
        }
    }
}
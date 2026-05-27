namespace FileOrganizerSimulator
{
    // Represents one simulated file.
    public class FileItem
    {
        public string FileName { get; set; }

        public string FileExtension { get; set; }

        public string SuggestedFolder { get; set; }

        public FileItem(string fileName, string fileExtension)
        {
            FileName = fileName;
            FileExtension = fileExtension;
            SuggestedFolder = "Unsorted";
        }
    }
}
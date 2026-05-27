using System;
using System.Collections.Generic;

namespace FileOrganizerSimulator
{
    // Handles simulated file organization logic.
    public class FileOrganizer
    {
        private List<FileItem> files = new List<FileItem>();

        public void AddFile()
        {
            Console.WriteLine("\n=== Add Simulated File ===");
            Console.WriteLine("Enter a file name with an extension.");
            Console.WriteLine("Examples: resume.pdf, familyphoto.jpg, budget.xlsx, notes.txt\n");

            Console.Write("File name: ");
            string input = Console.ReadLine().Trim();

            if (!input.Contains("."))
            {
                Console.WriteLine("Invalid file name. Please include a file extension like .pdf or .jpg.");
                return;
            }

            string extension = GetExtension(input);

            FileItem newFile = new FileItem(input, extension);

            // Decide which folder this file should go into.
            newFile.SuggestedFolder = DetermineFolder(extension);

            files.Add(newFile);

            Console.WriteLine($"\nFile added successfully.");
            Console.WriteLine($"Suggested folder: {newFile.SuggestedFolder}");
        }

        public void ViewAllFiles()
        {
            Console.WriteLine("\n=== All Simulated Files ===");

            if (files.Count == 0)
            {
                Console.WriteLine("No files have been added yet.");
                return;
            }

            foreach (FileItem file in files)
            {
                DisplayFile(file);
            }
        }

        public void OrganizeFiles()
        {
            Console.WriteLine("\n=== Organization Summary ===");

            if (files.Count == 0)
            {
                Console.WriteLine("No files available to organize.");
                return;
            }

            int documentCount = 0;
            int imageCount = 0;
            int spreadsheetCount = 0;
            int codeCount = 0;
            int otherCount = 0;

            foreach (FileItem file in files)
            {
                if (file.SuggestedFolder == "Documents")
                {
                    documentCount++;
                }
                else if (file.SuggestedFolder == "Images")
                {
                    imageCount++;
                }
                else if (file.SuggestedFolder == "Spreadsheets")
                {
                    spreadsheetCount++;
                }
                else if (file.SuggestedFolder == "Code Files")
                {
                    codeCount++;
                }
                else
                {
                    otherCount++;
                }
            }

            Console.WriteLine($"Documents: {documentCount}");
            Console.WriteLine($"Images: {imageCount}");
            Console.WriteLine($"Spreadsheets: {spreadsheetCount}");
            Console.WriteLine($"Code Files: {codeCount}");
            Console.WriteLine($"Other Files: {otherCount}");
        }

        public void SearchFiles()
        {
            Console.WriteLine("\n=== Search Files ===");
            Console.WriteLine("Search by file name, extension, or suggested folder.");
            Console.WriteLine("Examples: pdf, jpg, Documents, resume\n");

            Console.Write("Search term: ");
            string searchTerm = Console.ReadLine().ToLower();

            bool found = false;

            foreach (FileItem file in files)
            {
                bool nameMatches = file.FileName.ToLower().Contains(searchTerm);
                bool extensionMatches = file.FileExtension.ToLower().Contains(searchTerm);
                bool folderMatches = file.SuggestedFolder.ToLower().Contains(searchTerm);

                if (nameMatches || extensionMatches || folderMatches)
                {
                    DisplayFile(file);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching files found.");
            }
        }

        // Gets the extension from the file name.
        // Example: resume.pdf becomes pdf.
        private string GetExtension(string fileName)
        {
            int dotIndex = fileName.LastIndexOf('.');

            string extension = fileName.Substring(dotIndex + 1);

            return extension.ToLower();
        }

        // Determines which folder a file should go into.
        private string DetermineFolder(string extension)
        {
            if (extension == "pdf" || extension == "docx" || extension == "txt")
            {
                return "Documents";
            }
            else if (extension == "jpg" || extension == "jpeg" || extension == "png" || extension == "gif")
            {
                return "Images";
            }
            else if (extension == "xlsx" || extension == "csv")
            {
                return "Spreadsheets";
            }
            else if (extension == "cs" || extension == "cpp" || extension == "java" || extension == "py")
            {
                return "Code Files";
            }
            else
            {
                return "Other Files";
            }
        }

        private void DisplayFile(FileItem file)
        {
            Console.WriteLine($"\nFile Name: {file.FileName}");
            Console.WriteLine($"Extension: .{file.FileExtension}");
            Console.WriteLine($"Suggested Folder: {file.SuggestedFolder}");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace FileManager.Information
{
    public class SearchManager
    {
        public static SearchResult SearchFiles(string folderPath, string searchPattern)
        {
            SearchResult result = new SearchResult();

            if (string.IsNullOrWhiteSpace(folderPath))
            {
                result.ErrorMessage = "Folder path cannot be empty";
                return result;
            }

            if (!Directory.Exists(folderPath))
            {
                result.ErrorMessage = "Folder does not exist";
                return result;
            }

            if (string.IsNullOrWhiteSpace(searchPattern))
            {
                result.ErrorMessage = "Search pattern cannot be empty";
                return result;
            }

            try
            {
                EnumerationOptions options = new EnumerationOptions();
                options.RecurseSubdirectories = true;   // ابحث في الفولدرات الفرعية
                options.IgnoreInaccessible = true;      // تخطّى الممنوع بدل ما تفشل

                result.Files = Directory.GetFiles(folderPath, searchPattern, options);
                result.Success = true;
                result.ErrorMessage = "";
            }
            catch (Exception ex)
            {
                result.Files = Array.Empty<string>();
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }
            return result;

        }
    }
}
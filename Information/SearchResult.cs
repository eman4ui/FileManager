using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text;
namespace FileManager.Information
{
    public class SearchResult
    {
        public string[] Files { get; set; }  //property
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }


        // Constructor
        public SearchResult()
        {
            Files = Array.Empty<string>();
            ErrorMessage = "";
            Success = false;
        }

    }
}
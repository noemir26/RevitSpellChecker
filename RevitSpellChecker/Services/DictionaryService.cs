using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.IO;

namespace RevitSpellChecker.Services
{
    public class DictionaryService
    {
        private readonly string _folderPath;
        private readonly string _dictionaryPath;

        public DictionaryService()
        {
            _folderPath =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ApplicationData),
                    "RevitSpellChecker");

            _dictionaryPath =
                Path.Combine(
                    _folderPath,
                    "UserDictionary.json");
        }

        public HashSet<string> Load()
        {
            if (!File.Exists(_dictionaryPath))
                return new HashSet<string>();

            return JsonConvert.DeserializeObject<HashSet<string>>
                   (
                       File.ReadAllText(_dictionaryPath)
                   ) ?? new HashSet<string>();
        }

        public void Save(HashSet<string> words)
        {
            Directory.CreateDirectory(_folderPath);

            File.WriteAllText(
                _dictionaryPath,
                JsonConvert.SerializeObject(
                    words,
                    Formatting.Indented));
        }
    }
}
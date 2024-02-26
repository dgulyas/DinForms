using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HoleGame.State
{
    public class SaveManager
    {
        string SaveFolderPath = "";

        public void Save(GameState gs)
        {
            var jsonSave = JsonSerializer.Serialize(gs);

            var folderPath = GetSaveFolderPath();
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, "HoleGame.json");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var file = File.OpenWrite(filePath);
            using StreamWriter fileStream = new StreamWriter(file);
            fileStream.Write(jsonSave);
        }

        public void Load(GameState gs)
        {
            //TODO: Write load function
        }

        private string GetSaveFolderPath()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(path, "HoleGame");
        }

    }
}

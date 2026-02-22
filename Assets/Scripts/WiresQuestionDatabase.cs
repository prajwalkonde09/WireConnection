using System.IO;
using UnityEngine;
using System.Collections.Generic;

// namespace Eduzo.Games.Wires.Data
// {
//     [CreateAssetMenu(fileName = "Wires Question Database",
//         menuName = "Eduzo/Games/Wires/Question Database")]
//     public class WiresQuestionDatabase : ScriptableObject
//     {
//         public List<WiresQuestion> Questions = new List<WiresQuestion>();

//         public void ClearAll()
//         {
//             Questions.Clear();
//         }
//     }
// }
namespace Eduzo.Games.Wires.Data
{
    [System.Serializable]
    public class WiresQuestionDatabase
    {
        public List<WiresQuestion> Questions = new List<WiresQuestion>();
    }

    public static class WiresDatabaseManager
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "wires_questions.json");

        public static WiresQuestionDatabase Database = new WiresQuestionDatabase();

        public static void Save()
        {
            string json = JsonUtility.ToJson(Database, true);
            File.WriteAllText(FilePath, json);
        }

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Database = JsonUtility.FromJson<WiresQuestionDatabase>(json);
            }
            else
            {
                Database = new WiresQuestionDatabase();
            }
        }

        public static void Clear()
        {
            Database.Questions.Clear();
            Save();
        }
    }
}
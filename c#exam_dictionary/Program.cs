using System.Text.Json;

namespace c_exam_dictionary
{
    public class Program
    {
        static string dataD = "Dictionaries";

        static string GetDictionaryPath(string name) => 
            Path.Combine(dataD, name + ".json");
        static Dictionary<string, List<string>> LoadDictionary(string name)
        {
            string path = GetDictionaryPath(name);
            if (!File.Exists(path))
            {
                Console.WriteLine("NOT FOUND!");
                return null;
            }
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Dictionary
                <string, List<string>>>(json);
        }

        static void SaveDictionary(string name, Dictionary<string, List<string>> dict)
        {
            string path = GetDictionaryPath(name);
            string json = JsonSerializer.Serialize(dict,
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        static void CreateDictionary()
        {
            Console.Write("Enter dictionary name: ");
            string name = Console.ReadLine().Trim();
            string path = GetDictionaryPath(name);
            if (File.Exists(path))
            {
                Console.WriteLine("ALREADY EXISTS");
                return;
            }
            SaveDictionary(name, new Dictionary<string, List<string>>());
            Console.WriteLine($"Dictionary '{name}' is created");
        }

        static void AddWord()
        {
            Console.Write("Dictionary name: ");
            string name = Console.ReadLine();
            var dict = LoadDictionary(name);
            if (dict == null) return;

            Console.Write("Enter word: ");
            string word = Console.ReadLine().Trim();
            Console.Write("Enter translation or few: ");
            string[] translations = Console.ReadLine().Split(',');

            if (!dict.ContainsKey(word))
                dict[word] = new List<string>();

            foreach (var t in translations)
            {
                string tr = t.Trim();
                if (!string.IsNullOrEmpty(tr) && !dict[word].Contains(tr))
                    dict[word].Add(tr);
            }

            SaveDictionary(name, dict);
            Console.WriteLine("Word is added");
        }

        static void ReplaceWordOrTranslation()
        {
            Console.Write("Dictionary name: ");
            string name = Console.ReadLine();
            var dict = LoadDictionary(name);
            if (dict == null) return;

            Console.Write("Which word you`d like to replace?: ");
            string word = Console.ReadLine().Trim();
            if (!dict.ContainsKey(word))
            {
                Console.WriteLine("NO SUCH WORD");
                return;
            }

            Console.WriteLine("1. Replace the whole word");
            Console.WriteLine("2. Replace translation");
            string ch = Console.ReadLine();

            if (ch == "1")
            {
                Console.Write("New word: ");
                string newWord = Console.ReadLine().Trim();
                dict[newWord] = dict[word];
                dict.Remove(word);
            }
            else if (ch == "2")
            {
                Console.WriteLine("Translations: "
                    + string.Join(", ", dict[word]));
                Console.Write("WHich one to replace?: ");
                string oldTr = Console.ReadLine().Trim();
                if (!dict[word].Contains(oldTr))
                {
                    Console.WriteLine("NO SUCH TRANSLATION");
                    return;
                }
                Console.Write("New tanslation: ");
                string newTr = Console.ReadLine().Trim();
                int i = dict[word].IndexOf(oldTr);
                dict[word][i] = newTr;
            }

            SaveDictionary(name, dict);
            Console.WriteLine("Saved");
        }

        static void DeleteWordOrTranslation()
        {
            Console.Write("Dictionary name: ");
            string name = Console.ReadLine();
            var dict = LoadDictionary(name);
            if (dict == null) return;

            Console.Write("Enter word: ");
            string word = Console.ReadLine().Trim();
            if (!dict.ContainsKey(word))
            {
                Console.WriteLine("NO SUCH WORD");
                return;
            }

            Console.WriteLine("1. Delete the whole word");
            Console.WriteLine("2. Delete the whole");
            string ch = Console.ReadLine();

            if (ch == "1")
            {
                dict.Remove(word);
                Console.WriteLine("Deleted");
            }
            else if (ch == "2")
            {
                Console.WriteLine("Translations: " + 
                    string.Join(", ", dict[word]));
                Console.Write("Enter translation to delete: ");
                string tr = Console.ReadLine().Trim();
                if (!dict[word].Contains(tr))
                {
                    Console.WriteLine("NO SUCH TRANSLATON");
                    return;
                }
                if (dict[word].Count == 1)
                {
                    Console.WriteLine("YOU CANT DELETE THE LAST TRANSLATION");
                    return;
                }
                dict[word].Remove(tr);
                Console.WriteLine("Delete");
            }

            SaveDictionary(name, dict);
            Console.WriteLine("Saved");
        }

        static void SearchTranslation()
        {
            Console.Write("Dictionary name: ");
            string name = Console.ReadLine();
            var dict = LoadDictionary(name);
            if (dict == null) return;

            Console.Write("Word search: ");
            string word = Console.ReadLine().Trim();

            if (dict.ContainsKey(word))
            {
                Console.WriteLine("Transaltion(s): " 
                    + string.Join(", ", dict[word]));
            }
            else
            {
                Console.WriteLine("NO SUCH WORD");
            }
        }

        static void ExportWord()
        {
            Console.Write("Dictionary name: ");
            string name = Console.ReadLine();
            var dict = LoadDictionary(name);
            if (dict == null) return;

            Console.Write("What word you`d like to export?: ");
            string word = Console.ReadLine().Trim();

            if (!dict.ContainsKey(word))
            {
                Console.WriteLine("NO SUCH WORD");
                return;
            }

            string exportFile = word + "_export.txt";
            File.WriteAllText(exportFile, $"{word} ->" +
                $" {string.Join(", ", dict[word])}");
            Console.WriteLine($"Exported to: {exportFile}");
        }


        static void Main(string[] args)
        {
            while (true)
            {
                Directory.CreateDirectory(dataD);

                Console.WriteLine("1 Create new Dictionary");
                Console.WriteLine("2 Add tarnslation");
                Console.WriteLine("3 Replace word or translation");
                Console.WriteLine("4 Delete word or translation");
                Console.WriteLine("5 Search for translation");
                Console.WriteLine("6 Export translation");

                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": CreateDictionary(); break;
                    case "2": AddWord(); break;
                    case "3": ReplaceWordOrTranslation(); break;
                    case "4": DeleteWordOrTranslation(); break;
                    case "5": SearchTranslation(); break;
                    case "6": ExportWord(); break;

                    default: Console.WriteLine("WRONG CHOICE"); break;

                }
            }

            Console.ReadLine();
        }
    }
}

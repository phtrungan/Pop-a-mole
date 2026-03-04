using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;
using System.IO;

public static class Utillities
{
    public static string ToKey(this object obj)
    {
        return "K_" + obj.ToString();
    }
    public static int FromKey(this string obj)
    {
        string[] s = obj.Split('_');
        return int.Parse(s[1]);
    }
    public static string ToTimeSpanFormatDateString(this int second)
    {
        TimeSpan intervalReach = TimeSpan.FromSeconds(second);
        string s = intervalReach.ToString();

        string[] sArray = s.Split('.');
        if (sArray.Length <= 1)
            return sArray[0];
        else
            return sArray[0] + " Day " + sArray[1];

    }
    //MenuCommand cmd
    [MenuItem("Assets/Create Quest Script")]
    public static void CreateQuestBehaviourScript()
    {
        ConfigQuest cfQuest = Resources.Load("DataTable/ConfigQuest", typeof(ScriptableObject)) as ConfigQuest;
        foreach (ConfigQuestRecord e in cfQuest.GetAllRecord())
        {
            string name = "QuestItemLog_" + e.ID;
            string classParent = "QuestItemLog";

            string copyPath = "Assets/Scripts/Achievement/Quest/" + name + ".cs";
            Debug.Log("Creating Classfile: " + copyPath);

            if (File.Exists(copyPath) == false)
            { // do not overwrite
                using (StreamWriter outfile =
                    new StreamWriter(copyPath))
                {
                    outfile.WriteLine("using UnityEngine;");
                    outfile.WriteLine("using System.Collections;");
                    outfile.WriteLine("");
                    outfile.WriteLine("public class " + name + " : " + classParent + " {");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" // Use this for initialization");
                    outfile.WriteLine(" void Start () {");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" }");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" // Update is called once per frame");
                    outfile.WriteLine(" void Update () {");
                    outfile.WriteLine(" ");
                    outfile.WriteLine(" }");
                    outfile.WriteLine("}");
                }//File written
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }


    //MenuCommand cmd
    [MenuItem("Assets/Create Quest Prefab")]
    public static void CreateQuestBehaviourPrefab()
    {
        ConfigQuest cfQuest = Resources.Load("DataTable/ConfigQuest", typeof(ScriptableObject)) as ConfigQuest;
        foreach (ConfigQuestRecord e in cfQuest.GetAllRecord())
        {
            string name = "QuestItemLog_" + e.ID;
            string localPath = "Assets/Resources/Achievement/Quest/" + name + ".prefab";
            if (File.Exists(localPath) == false)
            {
                GameObject obj = new GameObject();
                obj.AddComponent(System.Type.GetType(name));
                // Create the new Prefab.

                PrefabUtility.SaveAsPrefabAsset(obj, localPath);
            }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }



    ////QuestMissionLog
    //[MenuItem("Assets/Create QuestMissionLog Script")]
    //public static void QuestMissionLogScripts(MenuCommand cmd)
    //{
    //    ConfigQuestMission cfQuest = Resources.Load("DataTable/ConfigQuestMission", typeof(ScriptableObject)) as ConfigQuestMission;
    //    foreach (ConfigQuestMissionRecord e in cfQuest.GetAllRecord())
    //    {
    //        string name = "QuestMissionLog_" + e.ID;
    //        string classParent = "QuestMissionLog";

    //        string copyPath = "Assets/Scripts/Quest/QuestMission/" + name + ".cs";
    //        Debug.Log("Creating Classfile: " + copyPath);

    //        if (File.Exists(copyPath) == false)
    //        { // do not overwrite
    //            using (StreamWriter outfile =
    //                new StreamWriter(copyPath))
    //            {
    //                outfile.WriteLine("using UnityEngine;");
    //                outfile.WriteLine("using System.Collections;");
    //                outfile.WriteLine("");
    //                outfile.WriteLine("public class " + name + " : " + classParent + " {");
    //                outfile.WriteLine(" ");
    //                outfile.WriteLine(" ");

    //                outfile.WriteLine(" public override void ChecQuestLogData(object data) {");

    //                outfile.WriteLine(" }");
    //                outfile.WriteLine(" // Use this for initialization");
    //                outfile.WriteLine(" void Start () {");
    //                outfile.WriteLine(" ");
    //                outfile.WriteLine(" }");
    //                outfile.WriteLine(" ");
    //                outfile.WriteLine(" ");
    //                outfile.WriteLine(" // Update is called once per frame");
    //                outfile.WriteLine(" void Update () {");
    //                outfile.WriteLine(" ");
    //                outfile.WriteLine(" }");
    //                outfile.WriteLine("}");
    //            }//File written
    //        }

    //    }

    //    AssetDatabase.SaveAssets();
    //    AssetDatabase.Refresh();


    //}
    //[MenuItem("Assets/Create QuestMissionLog Prefab")]
    //public static void CreateQuestMissionPrefab(MenuCommand cmd)
    //{
    //    ConfigQuestMission cfQuest = Resources.Load("DataTable/ConfigQuestMission", typeof(ScriptableObject)) as ConfigQuestMission;
    //    foreach (ConfigQuestMissionRecord e in cfQuest.GetAllRecord())
    //    {
    //        string name = "QuestMissionLog_" + e.ID;
    //        string localPath = "Assets/Resources/Quest/" + name + ".prefab";
    //        if (File.Exists(localPath) == false)
    //        {
    //            GameObject obj = new GameObject();
    //            obj.AddComponent(Type.GetType(name));
    //            // Create the new Prefab.

    //            PrefabUtility.SaveAsPrefabAsset(obj, localPath);
    //        }


    //    }
    //    AssetDatabase.SaveAssets();
    //    AssetDatabase.Refresh();
    //}
}


#if UNITY_IOS
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public class UserTrackingUsagePostProcess
{ 
    const string trackingUsageDescription = 
        "Your data will be used to customize your game experience.";
     
    const string iosResourcesPath = "Assets/Plugins/iOS/Resources";
    const string xcodeResourcesFolder = "Resources";
    const string xcodeLocalizationExtension = "*.strings";
    
    [PostProcessBuild(1000)]
    public static void OnPostprocessBuild(BuildTarget target, string buildPath)
    {
        if (target != BuildTarget.iOS)
        {
            return;
        }
        
        var plistPath = Path.Combine(buildPath, "Info.plist");
        
        var plist = new PlistDocument();
        plist.ReadFromString(File.ReadAllText(plistPath));
        
        var rootDict = plist.root;
        rootDict.SetString("NSUserTrackingUsageDescription", trackingUsageDescription);
        
        File.WriteAllText(plistPath, plist.WriteToString());
        
        IncludeIOSResourcesToXcodeBuild(buildPath);
    }
    
    static void IncludeIOSResourcesToXcodeBuild(string buildPath)
    {
        var projPath = PBXProject.GetPBXProjectPath(buildPath);
        var pbxProject = new PBXProject();
        
        pbxProject.ReadFromString(File.ReadAllText(projPath));
        var targetGuid = pbxProject.GetUnityMainTargetGuid();
        var targetPath = Path.Combine(buildPath, xcodeResourcesFolder);
        
        var resources = new List<string>();
        CopyAndReplaceDirectory(iosResourcesPath, targetPath, xcodeLocalizationExtension);
        GetDirFileList(iosResourcesPath, ref resources, xcodeLocalizationExtension, xcodeResourcesFolder);
        
        foreach (var resource in resources)
        {
            var resourcesBuildPhase = pbxProject.GetResourcesBuildPhaseByTarget(targetGuid);
            var resourcesFilesGuid = pbxProject.AddFile(resource, resource);
            pbxProject.AddFileToBuildSection(targetGuid, resourcesBuildPhase, resourcesFilesGuid);
        }
        
        File.WriteAllText(projPath, pbxProject.WriteToString());
    }
    
    static void CopyAndReplaceDirectory(string srcPath, string destPath, string sourcePathSearchPattern)
    {
        if (Directory.Exists(destPath))
        {
            Directory.Delete(destPath);
        }
        
        if (File.Exists(destPath))
        {
            File.Delete(destPath);
        }
        
        Directory.CreateDirectory(destPath);
        
        foreach (var file in Directory.GetFiles(srcPath, sourcePathSearchPattern))
        {
            File.Copy(file, Path.Combine(destPath, Path.GetFileName(file)));
        }
        
        foreach (var dir in Directory.GetDirectories(srcPath))
        {
            CopyAndReplaceDirectory(dir, Path.Combine(destPath, Path.GetFileName(dir)), sourcePathSearchPattern);
        }
    }
    
    static void GetDirFileList(string dirPath, ref List<string> dirs, string dirPathSearchPattern, string subPathFrom = "")
    {
        foreach (var path in Directory.GetFiles(dirPath, dirPathSearchPattern))
        {
            dirs.Add(subPathFrom != "" ? path.Substring(path.IndexOf(subPathFrom, StringComparison.Ordinal)) : path);
        }
        
        if (Directory.GetDirectories(dirPath).Length > 0)
        {
            foreach (var path in Directory.GetDirectories(dirPath))
            {
                GetDirFileList(path, ref dirs, dirPathSearchPattern, subPathFrom);
            }
        }
    }
}
#endif

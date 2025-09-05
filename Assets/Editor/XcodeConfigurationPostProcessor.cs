#if UNITY_EDITOR && UNITY_IOS
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;
using System.Net;

namespace Editor
{
    internal class XcodeConfigurationPostProcessor : IPostprocessBuildWithReport
    {
        public int callbackOrder => Builder.BUILD_ORDER_CORE + 100;
        public void OnPostprocessBuild(BuildReport report)
        {
            var buildTarget = report.summary.platform;
            var pathToBuiltProject = report.summary.outputPath;

            if (buildTarget != BuildTarget.iOS)
            {
                return;
            }

            var xcodeProjectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            var xcodeProject = new PBXProject();
            xcodeProject.ReadFromFile(xcodeProjectPath);


            var mainTarget = xcodeProject.GetUnityMainTargetGuid();

            ConfigureCapabilities(mainTarget, xcodeProject, xcodeProjectPath, pathToBuiltProject);

        }

        void ConfigureCapabilities(string mainTargetGuid, PBXProject xcodeProject, string xcodeProjectPath, string projectPath)
        {
            var entitlementsPath = Path.Combine(projectPath, $"UnityProject.entitlements");

            var entitlementsPlist = new PlistDocument();
            entitlementsPlist.WriteToFile(entitlementsPath);

            xcodeProject.AddFile(entitlementsPath, entitlementsPath);
            xcodeProject.SetBuildProperty(mainTargetGuid, "CODE_SIGN_ENTITLEMENTS", entitlementsPath);


            var capabilityManager = new ProjectCapabilityManager(xcodeProjectPath, entitlementsPath, targetGuid: mainTargetGuid);

            var domainsList = DeepLinkConfig.Instance.DomainsList;
            if (domainsList.Count > 0)
            {
                var domainsWithProtocol = domainsList.ToArray().Select(domain => "applinks:" + domain).ToArray();
                capabilityManager.AddAssociatedDomains(domainsWithProtocol);

            }

            capabilityManager.WriteToFile();
            xcodeProject.WriteToFile(xcodeProjectPath);
        }
    }
}
#endif

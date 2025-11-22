using System.Collections.Generic;
using System.Linq;
using DialogueGraph.Editor;
using UnityEngine;

namespace DialogueGraph
{
    public class ECConverter
    {
        public ExportContainer Convert(EditorSaveFile saveFile)
        {
            if (saveFile == null || saveFile.Nodes.Count == 0)
                return null;
            
            ExportContainer exportData = new ExportContainer();
            exportData.Name = saveFile.fileName;

            foreach (var n in saveFile.Nodes)
            {
                var exp = NodeToExportData(n, saveFile.Links);
                exportData.Nodes.Add(exp);
            }

            //add entry point node
            var ep = new StatementExpData()
            {
                EntryPoint = true,
                ToId = saveFile.Links.First(x => saveFile.Nodes.TrueForAll(y => x.FromGuid != y.GUID)).ToGuid,
            };
            exportData.Nodes.Add(ep);
            return exportData;
        }

        private NodeExpData NodeToExportData(Node n, List<Link> links)
        {
            NodeExpData exp = default;
            switch (n.NodeType)
            {
                case "StatementNode":
                    exp = new StatementExpData
                    {
                        DialogueText = n.Text,
                        ID = n.GUID,
                        EndAction = n.EndAction,
                        IsEndDialogue = n.IsEnd,
                        SpeakerName = n.SpeakerName,
                        Tag = n.Tag,
                    };
                    exp.ToId = links.FirstOrDefault(x => x.FromGuid == exp.ID)?.ToGuid;

                    break;
                case "CaseNode":
                    exp = new CaseExpData
                    {
                        DialogueText = n.Text,
                        ID = n.GUID,
                        SpeakerName = n.SpeakerName,
                        Tag = n.Tag,
                    };
                    var l = links.Where(x => x.FromGuid == n.GUID).ToList();
                    for (var i = 0; i < n.Cases.Count; i++)
                    {
                        (exp as CaseExpData).Cases.Add(new Case()
                        {
                            Text = n.Cases[i],
                            ToID = links.FirstOrDefault(x => x.FromGuid == n.GUID &&
                                                             int.Parse($"{x.PortName[5]}") == i + 1)?.ToGuid,
                        });
                    }

                    break;
            }


            return exp;
        }
    }
}
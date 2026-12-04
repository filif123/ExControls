#if NETFRAMEWORK
using System.ComponentModel.Design;
#else
using Microsoft.DotNet.DesignTools.Designers.Actions;
#endif
namespace ExControls.Designers;

internal sealed class ExGroupBoxDesigner : DesignerParentControlBase<ExGroupBox>
{
    private DesignerActionListCollection? _actionLists;
    public override DesignerActionListCollection ActionLists => _actionLists ??= new DesignerActionListCollection { new ExGroupBoxActionList(ControlHost) };

    private sealed class ExGroupBoxActionList : DesignerActionListBase<ExGroupBox>
    {

        public ExGroupBoxActionList(ExGroupBox host) : base(host)
        {
        }

        public string Text
        {
            get => Host.Text;
            set
            {
                SetProperty(nameof(Text), value);
                DesignerActionService.Refresh(Host);
            }
        }

        public ExLook Look
        {
            get => Host.Look;
            set
            {
                SetProperty(nameof(Look), value);
                DesignerActionService.Refresh(Host);
            }
        }

        public DockStyle Dock
        {
            get => Host.Dock;
            set
            {
                SetProperty(nameof(Dock), value);
                DesignerActionService.Refresh(Host);
            }
        }

        public override DesignerActionItemCollection GetSortedActionItems()
        {
            var items = new DesignerActionItemCollection
            {
                new DesignerActionHeaderItem("Basic"),
                new DesignerActionPropertyItem(nameof(Text), "Header text:", "Basic"),
                new DesignerActionPropertyItem(nameof(Look), "Look", "Basic"),
                new DesignerActionPropertyItem(nameof(Dock), "Dock:", string.Empty)
            };
            return items;
        }
    }
}
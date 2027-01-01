using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tilemap_editor
{
    public class EventManager
    {

        public event MouseEventHandler MouseClickEvent;


        public void AddMouseEventHandler(MouseEventHandler handler)
        {
            // Check if the handler is already subscribed
            if (!IsMouseEventHandlerSubscribed(handler))
            {
                MouseClickEvent += handler;
                Console.WriteLine("Mouse event handler added.");
            }
            else
            {
                Console.WriteLine("Mouse event handler already exists.");
            }
        }

        private bool IsMouseEventHandlerSubscribed(MouseEventHandler handler)
        {
            if (MouseClickEvent == null)
                return false;

            foreach (Delegate existingHandler in MouseClickEvent.GetInvocationList())
            {
                if (existingHandler == handler)
                {
                    return true;
                }
            }
            return false;
        }
    }

}

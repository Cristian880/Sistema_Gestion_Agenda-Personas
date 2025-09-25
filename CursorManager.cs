using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_Agenda_Electronica
{
    public class CursorManager : IDisposable
    {
        private Form _form;
        private Cursor _previousCursor;

        public CursorManager(Form form)
        {
            _form = form;
            _previousCursor = form.Cursor;
            form.Cursor = Cursors.WaitCursor;
            Application.DoEvents();
        }

        public void Dispose()
        {
            _form.Cursor = _previousCursor;
            Application.DoEvents();
        }
    }
}

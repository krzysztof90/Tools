using System;
using System.Collections.Generic;
using System.Linq;

namespace Tools
{
    public class UndoManager
    {
        public Stack<EditAction> EditsUndo { get; set; }
        public Stack<EditAction> EditsRedo { get; set; }

        public delegate void EnableUndosEventHandler(string undoName, string redoName);
        private event EnableUndosEventHandler enableUndos;
        public event EnableUndosEventHandler EnableUndos
        {
            add { enableUndos += value; }
            remove { enableUndos -= value; }
        }

        public void Reset()
        {
            EditsUndo = new Stack<EditAction>();
            ResetRedos();
            OnEnableUndos();
        }

        public void OnEnableUndos()
        {
            //enableUndos?.Invoke(EditsUndo.Count > 0, EditsRedo.Count > 0);
            enableUndos?.Invoke((EditsUndo?.Count ?? 0) == 0 ? null : EditsUndo.Peek().Name, (EditsRedo?.Count ?? 0) == 0 ? null : EditsRedo.Peek().Name);
        }

        private void ResetRedos()
        {
            EditsRedo = new Stack<EditAction>();
        }

        public void RegisterEditAction(EditAction editAction)
        {
            EditsUndo.Push(editAction);
            ResetRedos();
            OnEnableUndos();
        }

        public void Undo()
        {
            EditAction editAction = EditsUndo.Pop();
            bool success = editAction.Undo();
            if (success)
                EditsRedo.Push(editAction);
            else
                EditsUndo.Push(editAction);
            OnEnableUndos();
        }

        public void Redo()
        {
            EditAction editAction = EditsRedo.Pop();
            bool success = editAction.Redo();
            if (success)
                EditsUndo.Push(editAction);
            else
                EditsRedo.Push(editAction);
            OnEnableUndos();
        }

        public void UndoAll()
        {
            while (EditsUndo.Any())
                Undo();
        }
    }
}

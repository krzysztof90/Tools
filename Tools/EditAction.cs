namespace Tools
{
    public abstract class EditAction
    {
        public abstract string Name { get;}

        public abstract bool Undo();
        public abstract bool Redo();

        public EditAction()
        {
        }
    }
}

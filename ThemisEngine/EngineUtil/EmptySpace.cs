namespace ThemisEngine.EngineUtil
{

    /// <summary>
    /// This class contains no controls, letting them by added at run time.
    /// This lets one-off spaces be created instead of creating a new class for every space.
    /// </summary>
    public class EmptySpace : BaseSpace
    {
        public override string ID { get => spaceTitle; set => spaceTitle = value; }

        private string spaceTitle;

        public EmptySpace(string st = ""){
            spaceTitle = st;
        }


        public override void Initialize()
        {}
    }
}
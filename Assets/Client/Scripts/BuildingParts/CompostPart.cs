namespace Client.BuildingParts
{
    public class CompostPart : BuildingPart
    {
        private BuildingPart[] _innerParts;
        
        protected void Start()
        {
            _innerParts = GetComponentsInChildren<BuildingPart>();
            
            if (isBlueprint)
            {
                ChangeInnerPartsToBlueprint();
            }
            else
            {
                ChangeInnerPartsToConstruction();
            }
        }

        public override void Construct()
        {
            ChangeInnerPartsToConstruction();
        }
        
        private void ChangeInnerPartsToBlueprint()
        {
            for (var i = 1; i < _innerParts.Length; i++)
            {
                _innerParts[i].ChangeToBlueprint();
            }
        }
        
        private void ChangeInnerPartsToConstruction()
        {
            for (var i = 1; i < _innerParts.Length; i++)
            {
                _innerParts[i].ChangeToConstruction();
            }
        }
    }
}
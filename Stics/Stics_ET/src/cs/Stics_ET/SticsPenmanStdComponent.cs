public class SticsPenmanStdComponent
{
    
    /// <summary>
    /// Constructor of the SticsPenmanStdComponent component")
    /// </summary>  
    public SticsPenmanStdComponent() { }
    

    //Declaration of the associated strategies
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double latentHeat
    {
        get
        {
             return _PsychrometricConstantFromLatentHeat.latentHeat; 
        }
        set
        {
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
            _PenmanPotentialET.latentHeat = value;
        }
    }

    public void  CalculateModel(SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPenmanStdComponent(SticsPenmanStdComponent toCopy): this() // copy constructor 
    {

        latentHeat = toCopy.latentHeat;
    }
    /// <summary>
    /// Initialization of SticsPenmanStd component
    /// </summary>
    public void Init(SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex)
    {
    }

}
public class SticsPriestleyTaylorStdComponent
{
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorStdComponent component")
    /// </summary>  
    public SticsPriestleyTaylorStdComponent() { }
    

    //Declaration of the associated strategies
    NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation = new NetRadiationEquivalentEvaporation();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double latentHeat
    {
        get
        {
             return _NetRadiationEquivalentEvaporation.latentHeat; 
        }
        set
        {
            _NetRadiationEquivalentEvaporation.latentHeat = value;
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
        }
    }
    public double alphaPT
    {
        get
        {
             return _PriestleyTaylorPotentialET.alphaPT; 
        }
        set
        {
            _PriestleyTaylorPotentialET.alphaPT = value;
        }
    }

    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        _NetRadiationEquivalentEvaporation.CalculateModel(s,s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent toCopy): this() // copy constructor 
    {

        latentHeat = toCopy.latentHeat;
        alphaPT = toCopy.alphaPT;
    }
    /// <summary>
    /// Initialization of SticsPriestleyTaylorStd component
    /// </summary>
    public void Init(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
    }

}
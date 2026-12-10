public class SticsPriestleyTaylorComponent
{
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorComponent component")
    /// </summary>  
    public SticsPriestleyTaylorComponent() { }
    

    //Declaration of the associated strategies
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double latentHeat
    {
        get
        {
             return _PsychrometricConstantFromLatentHeat.latentHeat; 
        }
        set
        {
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
            _NetRadiationEquilibrium.latentHeat = value;
        }
    }
    public double albedo
    {
        get
        {
             return _NetRadiationEquilibrium.albedo; 
        }
        set
        {
            _NetRadiationEquilibrium.albedo = value;
        }
    }
    public double transmissionCoefficient
    {
        get
        {
             return _NetRadiationEquilibrium.transmissionCoefficient; 
        }
        set
        {
            _NetRadiationEquilibrium.transmissionCoefficient = value;
        }
    }
    public double netLongwaveConstant
    {
        get
        {
             return _NetRadiationEquilibrium.netLongwaveConstant; 
        }
        set
        {
            _NetRadiationEquilibrium.netLongwaveConstant = value;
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

    public void  CalculateModel(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiationEquilibrium.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent toCopy): this() // copy constructor 
    {

        latentHeat = toCopy.latentHeat;
        albedo = toCopy.albedo;
        transmissionCoefficient = toCopy.transmissionCoefficient;
        netLongwaveConstant = toCopy.netLongwaveConstant;
        alphaPT = toCopy.alphaPT;
    }
    /// <summary>
    /// Initialization of SticsPriestleyTaylor component
    /// </summary>
    public void Init(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
    }

}
public class SticsPriestleyTaylorOriginalComponent
{
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorOriginalComponent component")
    /// </summary>  
    public SticsPriestleyTaylorOriginalComponent() { }
    

    //Declaration of the associated strategies
    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double atmosphericPressure
    {
        get
        {
             return _PsychrometricConstant.atmosphericPressure; 
        }
        set
        {
            _PsychrometricConstant.atmosphericPressure = value;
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
    public double latentHeat
    {
        get
        {
             return _NetRadiationEquilibrium.latentHeat; 
        }
        set
        {
            _NetRadiationEquilibrium.latentHeat = value;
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

    public void  CalculateModel(SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex)
    {
        _PsychrometricConstant.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiationEquilibrium.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent toCopy): this() // copy constructor 
    {

        atmosphericPressure = toCopy.atmosphericPressure;
        albedo = toCopy.albedo;
        latentHeat = toCopy.latentHeat;
        transmissionCoefficient = toCopy.transmissionCoefficient;
        netLongwaveConstant = toCopy.netLongwaveConstant;
        alphaPT = toCopy.alphaPT;
    }
    /// <summary>
    /// Initialization of SticsPriestleyTaylorOriginal component
    /// </summary>
    public void Init(SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex)
    {
    }

}
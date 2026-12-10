using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPriestleyTaylorOriginal component
/// </summary>
public class SticsPriestleyTaylorOriginalComponent 
{

    /// <summary>
    ///  constructor of SticsPriestleyTaylorOriginal component
    /// </summary>
    public SticsPriestleyTaylorOriginalComponent() {}

    //Declaration of the associated strategies
    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    /// <summary>
    /// Gets and sets the atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    /// </summary>
    [Description("atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm")] 
    [Units("mbar")] 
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

    /// <summary>
    /// Gets and sets the surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    /// </summary>
    [Description("surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23")] 
    [Units("")] 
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

    /// <summary>
    /// Gets and sets the latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    /// </summary>
    [Description("latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43")] 
    [Units("MJ kg-1")] 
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

    /// <summary>
    /// Gets and sets the shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("")] 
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

    /// <summary>
    /// Gets and sets the constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("MJ m-2 d-1")] 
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

    /// <summary>
    /// Gets and sets the Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    /// </summary>
    [Description("Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40")] 
    [Units("")] 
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

    /// <summary>
    /// Algorithm of SticsPriestleyTaylorOriginal component
    /// </summary>
    public void CalculateModel(SticsPriestleyTaylorOriginalState s,SticsPriestleyTaylorOriginalState s1,SticsPriestleyTaylorOriginalRate r,SticsPriestleyTaylorOriginalAuxiliary a,SticsPriestleyTaylorOriginalExogenous ex)
    {
        _PsychrometricConstant.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiationEquilibrium.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPriestleyTaylorOriginal component
    /// </summary>
    public void Init(SticsPriestleyTaylorOriginalState s, SticsPriestleyTaylorOriginalState s1, SticsPriestleyTaylorOriginalRate r, SticsPriestleyTaylorOriginalAuxiliary a, SticsPriestleyTaylorOriginalExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPriestleyTaylorOriginal component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPriestleyTaylorOriginalComponent(SticsPriestleyTaylorOriginalComponent toCopy): this() // copy constructor 
    {
        atmosphericPressure = toCopy.atmosphericPressure;
        albedo = toCopy.albedo;
        latentHeat = toCopy.latentHeat;
        transmissionCoefficient = toCopy.transmissionCoefficient;
        netLongwaveConstant = toCopy.netLongwaveConstant;
        alphaPT = toCopy.alphaPT;
}
}
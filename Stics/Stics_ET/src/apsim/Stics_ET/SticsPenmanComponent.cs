using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPenman component
/// </summary>
public class SticsPenmanComponent 
{

    /// <summary>
    ///  constructor of SticsPenman component
    /// </summary>
    public SticsPenmanComponent() {}

    //Declaration of the associated strategies
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    /// <summary>
    /// Gets and sets the latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
    /// </summary>
    [Description("latent heat of vaporisation; one of the three AgMIP ET2 treatment levels")] 
    [Units("MJ kg-1")] 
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

    /// <summary>
    /// Gets and sets the latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    /// </summary>
    [Description("latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT")] 
    [Units("degree")] 
    public double latitude
    {
        get
        {
             return _ExtraterrestrialRadiation.latitude; 
        }
        set
        {
            _ExtraterrestrialRadiation.latitude = value;
        }
    }

    /// <summary>
    /// Gets and sets the offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    /// </summary>
    [Description("offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90")] 
    [Units("")] 
    public double angstromA
    {
        get
        {
             return _InsolationFraction.angstromA; 
        }
        set
        {
            _InsolationFraction.angstromA = value;
        }
    }

    /// <summary>
    /// Gets and sets the slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    /// </summary>
    [Description("slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90")] 
    [Units("")] 
    public double angstromB
    {
        get
        {
             return _InsolationFraction.angstromB; 
        }
        set
        {
            _InsolationFraction.angstromB = value;
        }
    }

    /// <summary>
    /// Gets and sets the surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    /// </summary>
    [Description("surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23")] 
    [Units("")] 
    public double albedo
    {
        get
        {
             return _NetRadiation.albedo; 
        }
        set
        {
            _NetRadiation.albedo = value;
        }
    }

    /// <summary>
    /// Algorithm of SticsPenman component
    /// </summary>
    public void CalculateModel(SticsPenmanState s,SticsPenmanState s1,SticsPenmanRate r,SticsPenmanAuxiliary a,SticsPenmanExogenous ex)
    {
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _SaturationVapourPressureDeficit.CalculateModel(s,s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _ExtraterrestrialRadiation.CalculateModel(s,s1, r, a, ex);
        _InsolationFraction.CalculateModel(s,s1, r, a, ex);
        _NetRadiation.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPenman component
    /// </summary>
    public void Init(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPenman component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPenmanComponent(SticsPenmanComponent toCopy): this() // copy constructor 
    {
        latentHeat = toCopy.latentHeat;
        latitude = toCopy.latitude;
        angstromA = toCopy.angstromA;
        angstromB = toCopy.angstromB;
        albedo = toCopy.albedo;
}
}
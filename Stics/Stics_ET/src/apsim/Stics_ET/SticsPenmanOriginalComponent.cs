using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPenmanOriginal component
/// </summary>
public class SticsPenmanOriginalComponent 
{

    /// <summary>
    ///  constructor of SticsPenmanOriginal component
    /// </summary>
    public SticsPenmanOriginalComponent() {}

    //Declaration of the associated strategies
    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    LatentHeatOfVaporization _LatentHeatOfVaporization = new LatentHeatOfVaporization();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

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
    /// Gets and sets the true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does
    /// </summary>
    [Description("true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does")] 
    [Units("")] 
    public bool prescribeLatentHeat
    {
        get
        {
             return _LatentHeatOfVaporization.prescribeLatentHeat; 
        }
        set
        {
            _LatentHeatOfVaporization.prescribeLatentHeat = value;
        }
    }

    /// <summary>
    /// Gets and sets the latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    /// </summary>
    [Description("latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43")] 
    [Units("MJ kg-1")] 
    public double latentHeatPrescribed
    {
        get
        {
             return _LatentHeatOfVaporization.latentHeatPrescribed; 
        }
        set
        {
            _LatentHeatOfVaporization.latentHeatPrescribed = value;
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
    /// Algorithm of SticsPenmanOriginal component
    /// </summary>
    public void CalculateModel(SticsPenmanOriginalState s,SticsPenmanOriginalState s1,SticsPenmanOriginalRate r,SticsPenmanOriginalAuxiliary a,SticsPenmanOriginalExogenous ex)
    {
        _PsychrometricConstant.CalculateModel(s,s1, r, a, ex);
        _LatentHeatOfVaporization.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _SaturationVapourPressureDeficit.CalculateModel(s,s1, r, a, ex);
        _ExtraterrestrialRadiation.CalculateModel(s,s1, r, a, ex);
        _InsolationFraction.CalculateModel(s,s1, r, a, ex);
        _NetRadiation.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPenmanOriginal component
    /// </summary>
    public void Init(SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPenmanOriginal component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPenmanOriginalComponent(SticsPenmanOriginalComponent toCopy): this() // copy constructor 
    {
        atmosphericPressure = toCopy.atmosphericPressure;
        prescribeLatentHeat = toCopy.prescribeLatentHeat;
        latentHeatPrescribed = toCopy.latentHeatPrescribed;
        latitude = toCopy.latitude;
        angstromA = toCopy.angstromA;
        angstromB = toCopy.angstromB;
        albedo = toCopy.albedo;
}
}
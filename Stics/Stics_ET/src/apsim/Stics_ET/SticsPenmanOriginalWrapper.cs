using APSIM.Shared.Utilities;
using Models.Climate;
using Models.Core;
using Models.Interfaces;
using Models.PMF;
using Models.Soils;
using Models.Surface;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models.Crop2ML;

/// <summary>
///  This class encapsulates the SticsPenmanOriginalComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SticsPenmanOriginalWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SticsPenmanOriginalState s;
    private SticsPenmanOriginalState s1;
    private SticsPenmanOriginalRate r;
    private SticsPenmanOriginalAuxiliary a;
    private SticsPenmanOriginalExogenous ex;
    private SticsPenmanOriginalComponent sticspenmanoriginalComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SticsPenmanOriginalComponent
    /// </summary>
    public SticsPenmanOriginalWrapper()
    {
        s = new SticsPenmanOriginalState();
        s1 = new SticsPenmanOriginalState();
        r = new SticsPenmanOriginalRate();
        a = new SticsPenmanOriginalAuxiliary();
        ex = new SticsPenmanOriginalExogenous();
        sticspenmanoriginalComponent = new SticsPenmanOriginalComponent();
    }

    /// <summary>
    ///  The get method of the Penman potential evapotranspiration; STICS etpp output variable
    /// </summary>
    [Description("Penman potential evapotranspiration; STICS etpp")]
    [Units("mm d-1")]
    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the psychrometric constant; STICS gamma output variable
    /// </summary>
    [Description("psychrometric constant; STICS gamma")]
    [Units("mbar degC-1")]
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    /// <summary>
    ///  The get method of the latent heat of vaporisation; STICS L output variable
    /// </summary>
    [Description("latent heat of vaporisation; STICS L")]
    [Units("MJ kg-1")]
    public double latentHeat{ get { return a.latentHeat;}} 
     

    /// <summary>
    ///  The get method of the slope of the saturation vapour pressure curve; STICS delt or deltat output variable
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS delt or deltat")]
    [Units("mbar degC-1")]
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     

    /// <summary>
    ///  The get method of the saturation vapour pressure deficit; STICS dsat output variable
    /// </summary>
    [Description("saturation vapour pressure deficit; STICS dsat")]
    [Units("mbar")]
    public double saturationDeficit{ get { return a.saturationDeficit;}} 
     

    /// <summary>
    ///  The get method of the saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa) output variable
    /// </summary>
    [Description("saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)")]
    [Units("mbar")]
    public double saturationVapourPressure{ get { return a.saturationVapourPressure;}} 
     

    /// <summary>
    ///  The get method of the daily extraterrestrial radiation; STICS rgex output variable
    /// </summary>
    [Description("daily extraterrestrial radiation; STICS rgex")]
    [Units("MJ m-2 d-1")]
    public double extraterrestrialRadiation{ get { return a.extraterrestrialRadiation;}} 
     

    /// <summary>
    ///  The get method of the solar declination output variable
    /// </summary>
    [Description("solar declination")]
    [Units("rad")]
    public double solarDeclination{ get { return a.solarDeclination;}} 
     

    /// <summary>
    ///  The get method of the relative insolation fraction; STICS fracinsol output variable
    /// </summary>
    [Description("relative insolation fraction; STICS fracinsol")]
    [Units("")]
    public double insolationFraction{ get { return a.insolationFraction;}} 
     

    /// <summary>
    ///  The get method of the net outgoing longwave radiation; STICS Rglo output variable
    /// </summary>
    [Description("net outgoing longwave radiation; STICS Rglo")]
    [Units("MJ m-2 d-1")]
    public double netLongwaveRadiation{ get { return a.netLongwaveRadiation;}} 
     

    /// <summary>
    ///  The get method of the net radiation; STICS rnetpen, protocol NETRAD output variable
    /// </summary>
    [Description("net radiation; STICS rnetpen, protocol NETRAD")]
    [Units("MJ m-2 d-1")]
    public double netRadiation{ get { return a.netRadiation;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SticsPenmanOriginalComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanOriginalWrapper(SticsPenmanOriginalWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SticsPenmanOriginalState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPenmanOriginalRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPenmanOriginalAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPenmanOriginalExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspenmanoriginalComponent = (toCopy.sticspenmanoriginalComponent != null) ? new SticsPenmanOriginalComponent(toCopy.sticspenmanoriginalComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SticsPenmanOriginalComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        sticspenmanoriginalComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SticsPenmanOriginalComponent
    /// </summary>
    private void loadParameters()
    {
        sticspenmanoriginalComponent.atmosphericPressure = 1000.0; 
        sticspenmanoriginalComponent.prescribeLatentHeat = false; 
        sticspenmanoriginalComponent.latentHeatPrescribed = 2.45; 
        sticspenmanoriginalComponent.latitude = 29.652; 
        sticspenmanoriginalComponent.angstromA = 0.18; 
        sticspenmanoriginalComponent.angstromB = 0.62; 
        sticspenmanoriginalComponent.albedo = 0.2; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SticsPenmanOriginalComponent
    /// </summary>
    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.vapourPressure = 10.0;
        ex.dayOfYear = 1;
        ex.globalRadiation = 10.0;
        ex.windSpeed = 2.0;
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        sticspenmanoriginalComponent.CalculateModel(s,s1, r, a, ex);
    }

}
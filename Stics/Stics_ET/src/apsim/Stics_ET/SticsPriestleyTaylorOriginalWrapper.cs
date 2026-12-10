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
///  This class encapsulates the SticsPriestleyTaylorOriginalComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SticsPriestleyTaylorOriginalWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SticsPriestleyTaylorOriginalState s;
    private SticsPriestleyTaylorOriginalState s1;
    private SticsPriestleyTaylorOriginalRate r;
    private SticsPriestleyTaylorOriginalAuxiliary a;
    private SticsPriestleyTaylorOriginalExogenous ex;
    private SticsPriestleyTaylorOriginalComponent sticspriestleytaylororiginalComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SticsPriestleyTaylorOriginalComponent
    /// </summary>
    public SticsPriestleyTaylorOriginalWrapper()
    {
        s = new SticsPriestleyTaylorOriginalState();
        s1 = new SticsPriestleyTaylorOriginalState();
        r = new SticsPriestleyTaylorOriginalRate();
        a = new SticsPriestleyTaylorOriginalAuxiliary();
        ex = new SticsPriestleyTaylorOriginalExogenous();
        sticspriestleytaylororiginalComponent = new SticsPriestleyTaylorOriginalComponent();
    }

    /// <summary>
    ///  The get method of the Priestley-Taylor potential evapotranspiration; STICS tetp output variable
    /// </summary>
    [Description("Priestley-Taylor potential evapotranspiration; STICS tetp")]
    [Units("mm d-1")]
    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the psychrometric constant; STICS gamma output variable
    /// </summary>
    [Description("psychrometric constant; STICS gamma")]
    [Units("mbar degC-1")]
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    /// <summary>
    ///  The get method of the slope of the saturation vapour pressure curve; STICS delt or deltat output variable
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS delt or deltat")]
    [Units("mbar degC-1")]
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     

    /// <summary>
    ///  The get method of the net radiation expressed as a water depth; STICS rnet in calceeq.f90 output variable
    /// </summary>
    [Description("net radiation expressed as a water depth; STICS rnet in calceeq.f90")]
    [Units("mm d-1")]
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     

    /// <summary>
    ///  The get method of the equilibrium evaporation; STICS eeq output variable
    /// </summary>
    [Description("equilibrium evaporation; STICS eeq")]
    [Units("mm d-1")]
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SticsPriestleyTaylorOriginalComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorOriginalWrapper(SticsPriestleyTaylorOriginalWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SticsPriestleyTaylorOriginalState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPriestleyTaylorOriginalRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPriestleyTaylorOriginalAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPriestleyTaylorOriginalExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspriestleytaylororiginalComponent = (toCopy.sticspriestleytaylororiginalComponent != null) ? new SticsPriestleyTaylorOriginalComponent(toCopy.sticspriestleytaylororiginalComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SticsPriestleyTaylorOriginalComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylororiginalComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SticsPriestleyTaylorOriginalComponent
    /// </summary>
    private void loadParameters()
    {
        sticspriestleytaylororiginalComponent.atmosphericPressure = 1000.0; 
        sticspriestleytaylororiginalComponent.albedo = 0.20; 
        sticspriestleytaylororiginalComponent.latentHeat = 2.5; 
        sticspriestleytaylororiginalComponent.transmissionCoefficient = 0.72; 
        sticspriestleytaylororiginalComponent.netLongwaveConstant = 0.9504; 
        sticspriestleytaylororiginalComponent.alphaPT = 1.26; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SticsPriestleyTaylorOriginalComponent
    /// </summary>
    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.globalRadiation = 10.0;
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        sticspriestleytaylororiginalComponent.CalculateModel(s,s1, r, a, ex);
    }

}
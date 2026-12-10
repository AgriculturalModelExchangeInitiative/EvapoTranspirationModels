using System;
using System.Collections.Generic;
using System.Linq;
class SticsPriestleyTaylorOriginalWrapper
{
    private SticsPriestleyTaylorOriginalState s;
    private SticsPriestleyTaylorOriginalState s1;
    private SticsPriestleyTaylorOriginalRate r;
    private SticsPriestleyTaylorOriginalAuxiliary a;
    private SticsPriestleyTaylorOriginalExogenous ex;
    private SticsPriestleyTaylorOriginalComponent sticspriestleytaylororiginalComponent;

    public SticsPriestleyTaylorOriginalWrapper()
    {
        s = new SticsPriestleyTaylorOriginalState();
        s1 = new SticsPriestleyTaylorOriginalState();
        r = new SticsPriestleyTaylorOriginalRate();
        a = new SticsPriestleyTaylorOriginalAuxiliary();
        ex = new SticsPriestleyTaylorOriginalExogenous();
        sticspriestleytaylororiginalComponent = new SticsPriestleyTaylorOriginalComponent();
        loadParameters();
    }

        double atmosphericPressure;
    double albedo;
    double latentHeat;
    double transmissionCoefficient;
    double netLongwaveConstant;
    double alphaPT;

    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    public SticsPriestleyTaylorOriginalWrapper(SticsPriestleyTaylorOriginalWrapper toCopy, bool copyAll) : this()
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

    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylororiginalComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        sticspriestleytaylororiginalComponent.atmosphericPressure = 1000.0; 
        sticspriestleytaylororiginalComponent.albedo = 0.20; 
        sticspriestleytaylororiginalComponent.latentHeat = 2.5; 
        sticspriestleytaylororiginalComponent.transmissionCoefficient = 0.72; 
        sticspriestleytaylororiginalComponent.netLongwaveConstant = 0.9504; 
        sticspriestleytaylororiginalComponent.alphaPT = 1.26; 
    }

    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.globalRadiation = 10.0;
    }

    public void EstimateSticsPriestleyTaylorOriginal(double meanTemperature, double globalRadiation)
    {
        ex.meanTemperature = meanTemperature;
        ex.globalRadiation = globalRadiation;
        sticspriestleytaylororiginalComponent.CalculateModel(s,s1, r, a, ex);
    }

}
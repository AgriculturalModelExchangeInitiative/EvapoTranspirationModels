using System;
using System.Collections.Generic;
using System.Linq;
class SticsPriestleyTaylorWrapper
{
    private SticsPriestleyTaylorState s;
    private SticsPriestleyTaylorState s1;
    private SticsPriestleyTaylorRate r;
    private SticsPriestleyTaylorAuxiliary a;
    private SticsPriestleyTaylorExogenous ex;
    private SticsPriestleyTaylorComponent sticspriestleytaylorComponent;

    public SticsPriestleyTaylorWrapper()
    {
        s = new SticsPriestleyTaylorState();
        s1 = new SticsPriestleyTaylorState();
        r = new SticsPriestleyTaylorRate();
        a = new SticsPriestleyTaylorAuxiliary();
        ex = new SticsPriestleyTaylorExogenous();
        sticspriestleytaylorComponent = new SticsPriestleyTaylorComponent();
        loadParameters();
    }

        double atmosphericPressure;
    double albedo;
    double latentHeat;
    double transmissionCoefficient;
    double netLongwaveConstant;
    double alphaPT;

    public double referenceEvapotranspiration{ get { return r.referenceEvapotranspiration;}} 
     
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    public SticsPriestleyTaylorWrapper(SticsPriestleyTaylorWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new SticsPriestleyTaylorState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPriestleyTaylorRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPriestleyTaylorAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPriestleyTaylorExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspriestleytaylorComponent = (toCopy.sticspriestleytaylorComponent != null) ? new SticsPriestleyTaylorComponent(toCopy.sticspriestleytaylorComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylorComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        sticspriestleytaylorComponent.atmosphericPressure = 1000.0; 
        sticspriestleytaylorComponent.albedo = 0.20; 
        sticspriestleytaylorComponent.latentHeat = 2.5; 
        sticspriestleytaylorComponent.transmissionCoefficient = 0.72; 
        sticspriestleytaylorComponent.netLongwaveConstant = 0.9504; 
        sticspriestleytaylorComponent.alphaPT = 1.26; 
    }

    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.globalRadiation = 10.0;
    }

    public void EstimateSticsPriestleyTaylor(double meanTemperature, double globalRadiation)
    {
        ex.meanTemperature = meanTemperature;
        ex.globalRadiation = globalRadiation;
        sticspriestleytaylorComponent.CalculateModel(s,s1, r, a, ex);
    }

}
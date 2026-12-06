using System;
using System.Collections.Generic;
using System.Linq;
class SticsPenmanWrapper
{
    private SticsPenmanState s;
    private SticsPenmanState s1;
    private SticsPenmanRate r;
    private SticsPenmanAuxiliary a;
    private SticsPenmanExogenous ex;
    private SticsPenmanComponent sticspenmanComponent;

    public SticsPenmanWrapper()
    {
        s = new SticsPenmanState();
        s1 = new SticsPenmanState();
        r = new SticsPenmanRate();
        a = new SticsPenmanAuxiliary();
        ex = new SticsPenmanExogenous();
        sticspenmanComponent = new SticsPenmanComponent();
        loadParameters();
    }

        double atmosphericPressure;
    bool prescribeLatentHeat;
    double latentHeatPrescribed;
    double latitude;
    double angstromA;
    double angstromB;
    double albedo;

    public double referenceEvapotranspiration{ get { return r.referenceEvapotranspiration;}} 
     
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
    public double saturationDeficit{ get { return a.saturationDeficit;}} 
     
    public double saturationVapourPressure{ get { return a.saturationVapourPressure;}} 
     
    public double latentHeat{ get { return a.latentHeat;}} 
     
    public double extraterrestrialRadiation{ get { return a.extraterrestrialRadiation;}} 
     
    public double solarDeclination{ get { return a.solarDeclination;}} 
     
    public double insolationFraction{ get { return a.insolationFraction;}} 
     
    public double netLongwaveRadiation{ get { return a.netLongwaveRadiation;}} 
     
    public double netRadiation{ get { return a.netRadiation;}} 
     

    public SticsPenmanWrapper(SticsPenmanWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new SticsPenmanState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPenmanRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPenmanAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPenmanExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspenmanComponent = (toCopy.sticspenmanComponent != null) ? new SticsPenmanComponent(toCopy.sticspenmanComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        sticspenmanComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        sticspenmanComponent.atmosphericPressure = 1000.0; 
        sticspenmanComponent.prescribeLatentHeat = false; 
        sticspenmanComponent.latentHeatPrescribed = 2.45; 
        sticspenmanComponent.latitude = 29.652; 
        sticspenmanComponent.angstromA = 0.18; 
        sticspenmanComponent.angstromB = 0.62; 
        sticspenmanComponent.albedo = 0.2; 
    }

    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.vapourPressure = 10.0;
        ex.dayOfYear = 1;
        ex.globalRadiation = 10.0;
        ex.windSpeed = 2.0;
    }

    public void EstimateSticsPenman(double meanTemperature, double vapourPressure, int dayOfYear, double globalRadiation, double windSpeed)
    {
        ex.meanTemperature = meanTemperature;
        ex.vapourPressure = vapourPressure;
        ex.dayOfYear = dayOfYear;
        ex.globalRadiation = globalRadiation;
        ex.windSpeed = windSpeed;
        sticspenmanComponent.CalculateModel(s,s1, r, a, ex);
    }

}
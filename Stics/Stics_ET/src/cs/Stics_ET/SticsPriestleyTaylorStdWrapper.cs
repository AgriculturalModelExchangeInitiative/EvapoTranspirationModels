using System;
using System.Collections.Generic;
using System.Linq;
class SticsPriestleyTaylorStdWrapper
{
    private SticsPriestleyTaylorStdState s;
    private SticsPriestleyTaylorStdState s1;
    private SticsPriestleyTaylorStdRate r;
    private SticsPriestleyTaylorStdAuxiliary a;
    private SticsPriestleyTaylorStdExogenous ex;
    private SticsPriestleyTaylorStdComponent sticspriestleytaylorstdComponent;

    public SticsPriestleyTaylorStdWrapper()
    {
        s = new SticsPriestleyTaylorStdState();
        s1 = new SticsPriestleyTaylorStdState();
        r = new SticsPriestleyTaylorStdRate();
        a = new SticsPriestleyTaylorStdAuxiliary();
        ex = new SticsPriestleyTaylorStdExogenous();
        sticspriestleytaylorstdComponent = new SticsPriestleyTaylorStdComponent();
        loadParameters();
    }

        double latentHeat;
    double alphaPT;

    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    public SticsPriestleyTaylorStdWrapper(SticsPriestleyTaylorStdWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new SticsPriestleyTaylorStdState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPriestleyTaylorStdRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPriestleyTaylorStdAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPriestleyTaylorStdExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspriestleytaylorstdComponent = (toCopy.sticspriestleytaylorstdComponent != null) ? new SticsPriestleyTaylorStdComponent(toCopy.sticspriestleytaylorstdComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylorstdComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        sticspriestleytaylorstdComponent.latentHeat = 2.5; 
        sticspriestleytaylorstdComponent.alphaPT = 1.26; 
    }

    private void setExogenous()
    {
        ex.netRadiation = 4.8096;
    }

    public void EstimateSticsPriestleyTaylorStd(double slopeVapourPressure, double netRadiation)
    {
        a.slopeVapourPressure = slopeVapourPressure;
        ex.netRadiation = netRadiation;
        sticspriestleytaylorstdComponent.CalculateModel(s,s1, r, a, ex);
    }

}
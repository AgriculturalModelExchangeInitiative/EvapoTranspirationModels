using System;
using System.Collections.Generic;
using System.Linq;
class SticsPenmanStdWrapper
{
    private SticsPenmanStdState s;
    private SticsPenmanStdState s1;
    private SticsPenmanStdRate r;
    private SticsPenmanStdAuxiliary a;
    private SticsPenmanStdExogenous ex;
    private SticsPenmanStdComponent sticspenmanstdComponent;

    public SticsPenmanStdWrapper()
    {
        s = new SticsPenmanStdState();
        s1 = new SticsPenmanStdState();
        r = new SticsPenmanStdRate();
        a = new SticsPenmanStdAuxiliary();
        ex = new SticsPenmanStdExogenous();
        sticspenmanstdComponent = new SticsPenmanStdComponent();
        loadParameters();
    }

        double latentHeat;

    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    public SticsPenmanStdWrapper(SticsPenmanStdWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new SticsPenmanStdState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPenmanStdRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPenmanStdAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPenmanStdExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspenmanstdComponent = (toCopy.sticspenmanstdComponent != null) ? new SticsPenmanStdComponent(toCopy.sticspenmanstdComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        sticspenmanstdComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        sticspenmanstdComponent.latentHeat = 2.45; 
    }

    private void setExogenous()
    {
        ex.windSpeed = 2.0;
    }

    public void EstimateSticsPenmanStd(double netRadiation, double slopeVapourPressure, double saturationDeficit, double windSpeed)
    {
        a.netRadiation = netRadiation;
        a.slopeVapourPressure = slopeVapourPressure;
        a.saturationDeficit = saturationDeficit;
        ex.windSpeed = windSpeed;
        sticspenmanstdComponent.CalculateModel(s,s1, r, a, ex);
    }

}
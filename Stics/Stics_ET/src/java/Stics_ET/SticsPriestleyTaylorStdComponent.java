public class SticsPriestleyTaylorStdComponent
{
    
    public SticsPriestleyTaylorStdComponent() { }

    NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation = new NetRadiationEquivalentEvaporation();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    public double getlatentHeat()
    { return _NetRadiationEquivalentEvaporation.getlatentHeat(); }
    public void setlatentHeat(double _latentHeat){
    _NetRadiationEquivalentEvaporation.setlatentHeat(_latentHeat);
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    }

    public double getalphaPT()
    { return _PriestleyTaylorPotentialET.getalphaPT(); }
    public void setalphaPT(double _alphaPT){
    _PriestleyTaylorPotentialET.setalphaPT(_alphaPT);
    }
    public void  Calculate_Model(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        _NetRadiationEquivalentEvaporation.Calculate_Model(s, s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
        _EquilibriumEvaporation.Calculate_Model(s, s1, r, a, ex);
        _PriestleyTaylorPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double latentHeat;
    private double alphaPT;
    public SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent toCopy) // copy constructor 
    {
        this.latentHeat = toCopy.getlatentHeat();
        this.alphaPT = toCopy.getalphaPT();

    }
}
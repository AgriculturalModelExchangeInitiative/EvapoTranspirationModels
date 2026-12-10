public class SticsPenmanStdComponent
{
    
    public SticsPenmanStdComponent() { }

    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double getlatentHeat()
    { return _PsychrometricConstantFromLatentHeat.getlatentHeat(); }
    public void setlatentHeat(double _latentHeat){
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    _PenmanPotentialET.setlatentHeat(_latentHeat);
    }
    public void  Calculate_Model(SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
        _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double latentHeat;
    public SticsPenmanStdComponent(SticsPenmanStdComponent toCopy) // copy constructor 
    {
        this.latentHeat = toCopy.getlatentHeat();

    }
}
#include "PsychrometricConstantFromLatentHeat.h"
#include "PenmanPotentialET.h"

namespace Stics_ET {
class SticsPenmanStdComponent
{
    private:
        double latentHeat ;
    public:
        SticsPenmanStdComponent();
        SticsPenmanStdComponent(SticsPenmanStdComponent& copy);
        void Calculate_Model(SticsPenmanStdState &s, SticsPenmanStdState &s1, SticsPenmanStdRate &r, SticsPenmanStdAuxiliary &a, SticsPenmanStdExogenous &ex);
        void Init(SticsPenmanStdState &s, SticsPenmanStdState &s1, SticsPenmanStdRate &r, SticsPenmanStdAuxiliary &a, SticsPenmanStdExogenous &ex);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);

        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat;
        PenmanPotentialET _PenmanPotentialET;

};
}

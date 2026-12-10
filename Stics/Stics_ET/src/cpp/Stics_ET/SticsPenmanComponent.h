#include "SlopeSaturationVapourPressure.h"
#include "SaturationVapourPressureDeficit.h"
#include "PsychrometricConstantFromLatentHeat.h"
#include "ExtraterrestrialRadiation.h"
#include "InsolationFraction.h"
#include "NetRadiation.h"
#include "PenmanPotentialET.h"

namespace Stics_ET {
class SticsPenmanComponent
{
    private:
        double latentHeat ;
        double latitude ;
        double angstromA ;
        double angstromB ;
        double albedo ;
    public:
        SticsPenmanComponent();
        SticsPenmanComponent(SticsPenmanComponent& copy);
        void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        void Init(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double getlatitude();
        void setlatitude(double _latitude);
        double getangstromA();
        void setangstromA(double _angstromA);
        double getangstromB();
        void setangstromB(double _angstromB);
        double getalbedo();
        void setalbedo(double _albedo);

        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure;
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit;
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat;
        ExtraterrestrialRadiation _ExtraterrestrialRadiation;
        InsolationFraction _InsolationFraction;
        NetRadiation _NetRadiation;
        PenmanPotentialET _PenmanPotentialET;

};
}

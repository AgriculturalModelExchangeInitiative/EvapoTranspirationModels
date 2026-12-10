// @@tagdynamic@@
// @@tagdepends: vle.discrete-time @@endtagdepends

#include <vle/DiscreteTime.hpp>
namespace vd = vle::devs;
namespace vv = vle::value;
// Definition du namespace de la classe du modele
namespace record {
using namespace std;
namespace Sticspriestleytaylorstd {
using namespace vle::discrete_time;
class Netradiationequilibrium: public DiscreteTimeDyn {
public:
    Netradiationequilibrium(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        albedo = (events.exist("albedo")) ? vv::toDouble(events.get("albedo")) : 0.20;
        latentHeat = (events.exist("latentHeat")) ? vv::toDouble(events.get("latentHeat")) : 2.5;
        transmissionCoefficient = (events.exist("transmissionCoefficient")) ? vv::toDouble(events.get("transmissionCoefficient")) : 0.72;
        netLongwaveConstant = (events.exist("netLongwaveConstant")) ? vv::toDouble(events.get("netLongwaveConstant")) : 0.9504;
        //  Variables gérées par ce composant
        netRadiationEquivalentEvaporation.init(this,"netRadiationEquivalentEvaporation", events);
        //  Variables gérées par un autre composant
        globalRadiation.init(this,"globalRadiation", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Netradiationequilibrium() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        netRadiationEquivalentEvaporation = (globalRadiation() * (1.0 - albedo) * transmissionCoefficient - netLongwaveConstant) / latentHeat;
    }
private:
    //Variables d'etat
    /**
    * @brief net radiation expressed as a water depth; STICS rnet in calceeq.f90 (mm d-1)
    */
    Var netRadiationEquivalentEvaporation;

    //Entrées
    /**
        * @brief global incident shortwave radiation; STICS trg, protocol SRAD (MJ m-2 d-1)
        */
    Var globalRadiation;

    //Paramètres du modele
    /**
    * @brief surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 ()
    */
    double albedo;
    /**
    * @brief latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 (MJ kg-1)
    */
    double latentHeat;
    /**
    * @brief shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter ()
    */
    double transmissionCoefficient;
    /**
    * @brief constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter (MJ m-2 d-1)
    */
    double netLongwaveConstant;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Netradiationequilibrium); // balise specifique VLE
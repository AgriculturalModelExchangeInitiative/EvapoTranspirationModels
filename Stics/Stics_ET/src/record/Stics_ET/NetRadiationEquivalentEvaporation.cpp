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
class Netradiationequivalentevaporation: public DiscreteTimeDyn {
public:
    Netradiationequivalentevaporation(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        latentHeat = (events.exist("latentHeat")) ? vv::toDouble(events.get("latentHeat")) : 2.5;
        //  Variables gérées par ce composant
        netRadiationEquivalentEvaporation.init(this,"netRadiationEquivalentEvaporation", events);
        //  Variables gérées par un autre composant
        netRadiation.init(this,"netRadiation", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Netradiationequivalentevaporation() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        netRadiationEquivalentEvaporation = netRadiation() / latentHeat;
    }
private:
    //Variables d'etat
    /**
    * @brief net radiation expressed as a water depth; STICS rnet in calceeq.f90 (mm d-1)
    */
    Var netRadiationEquivalentEvaporation;

    //Entrées
    /**
        * @brief net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux (MJ m-2 d-1)
        */
    Var netRadiation;

    //Paramètres du modele
    /**
    * @brief latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43 (MJ kg-1)
    */
    double latentHeat;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Netradiationequivalentevaporation); // balise specifique VLE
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
class Equilibriumevaporation: public DiscreteTimeDyn {
public:
    Equilibriumevaporation(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        //  Variables gérées par ce composant
        equilibriumEvaporation.init(this,"equilibriumEvaporation", events);
        //  Variables gérées par un autre composant
        slopeVapourPressure.init(this,"slopeVapourPressure", events);
        psychrometricConstant.init(this,"psychrometricConstant", events);
        netRadiationEquivalentEvaporation.init(this,"netRadiationEquivalentEvaporation", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Equilibriumevaporation() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        equilibriumEvaporation = equilibrium_from_intermediates(slopeVapourPressure(), psychrometricConstant(), netRadiationEquivalentEvaporation());
    }
private:
    //Variables d'etat
    /**
    * @brief equilibrium evaporation; STICS eeq (mm d-1)
    */
    Var equilibriumEvaporation;

    //Entrées
    /**
        * @brief slope of the saturation vapour pressure curve; STICS delt (mbar degC-1)
        */
    Var slopeVapourPressure;/**
        * @brief psychrometric constant; STICS gamma (mbar degC-1)
        */
    Var psychrometricConstant;/**
        * @brief net radiation as a water depth; STICS rnet (mm d-1)
        */
    Var netRadiationEquivalentEvaporation;

    //Paramètres du modele
    double Equilibriumevaporation:: equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation)
    {
        double res_cyml;
        res_cyml = slope / (slope + psychrometric_constant) * net_radiation;
        return res_cyml;
    }
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Equilibriumevaporation); // balise specifique VLE
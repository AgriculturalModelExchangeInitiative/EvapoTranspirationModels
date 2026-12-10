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
class Psychrometricconstantfromlatentheat: public DiscreteTimeDyn {
public:
    Psychrometricconstantfromlatentheat(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        latentHeat = (events.exist("latentHeat")) ? vv::toDouble(events.get("latentHeat")) : 2.45;
        //  Variables gérées par ce composant
        psychrometricConstant.init(this,"psychrometricConstant", events);
        //  Variables gérées par un autre composant
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Psychrometricconstantfromlatentheat() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double PROTOCOL_LATENT_HEAT_1 = 2.45;
        double PROTOCOL_LATENT_HEAT_2 = 2.49;
        double PROTOCOL_LATENT_HEAT_3 = 2.43;
        double PROTOCOL_PSYCON_1 = 0.648;
        double PROTOCOL_PSYCON_2 = 0.637;
        double PROTOCOL_PSYCON_3 = 0.653;
        double NOT_A_PROTOCOL_LEVEL = -1.0;
        if (latentHeat == PROTOCOL_LATENT_HEAT_1)
        {
            psychrometricConstant = PROTOCOL_PSYCON_1;
        }
        else if ( latentHeat == PROTOCOL_LATENT_HEAT_2)
        {
            psychrometricConstant = PROTOCOL_PSYCON_2;
        }
        else if ( latentHeat == PROTOCOL_LATENT_HEAT_3)
        {
            psychrometricConstant = PROTOCOL_PSYCON_3;
        }
        else
        {
            psychrometricConstant = NOT_A_PROTOCOL_LEVEL;
        }
    }
private:
    //Variables d'etat
    /**
    * @brief psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 (mbar degC-1)
    */
    Var psychrometricConstant;

    //Entrées

    //Paramètres du modele
    /**
    * @brief latent heat of vaporisation; one of the three AgMIP ET2 treatment levels (MJ kg-1)
    */
    double latentHeat;
};
}
}
DECLARE_DYNAMICS(record::Sticspriestleytaylorstd::Psychrometricconstantfromlatentheat); // balise specifique VLE
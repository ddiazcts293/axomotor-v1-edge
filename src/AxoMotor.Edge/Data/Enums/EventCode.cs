namespace AxoMotor.Edge.Data.Enums;

public enum EventCode
{
    // code, category, severity, description
    VE_DEV_STATS, // device, info, Actualización de estado de dispositivo
    VE_DEV_RESET, // device, info, Reinicio de dispositivo
    VE_DEV_CONTD, // device, info, Dispositivo conectado
    VE_DEV_DISCD, // device, low, Dispositivo desconectado
    VE_DEV_ERROR, // device, medium, Error de dispositivo
    VE_DEV_TAMPR, // device, critical, Manipulación detectada
    VE_VID_STOPD, // device, info, Grabación de video detenida
    VE_VID_START, // device, info, Grabación de video iniciada
    VE_CAM_ERROR, // device, medium, Fallo de cámara
    VE_BAT_LEVEL, // device, info, Actualización de nivel de batería
    VE_BAT_CRTCL, // device, medium, Nivel crítico de batería
    VE_STOR_FULL, // device, high, Almacenamiento lleno
    VE_STOR_FAIL, // device, high, Fallo de almacenamiento
    VE_SEN_STATS, // device, info, Actualización de estado de sensor
    VE_MOV_START, // sensor, info, Desplazamiento del vehículo iniciado
    VE_MOV_STOPD, // sensor, info, Desplazamiento del vehículo terminado
    VE_PARKG_DET, // sensor, info, Vehículo estacionado
    VE_ACTIV_DET, // sensor, info, Actividad dentro del vehículo detectada
    VE_IMPCT_DET, // sensor, medium, Impacto detectado
    VE_HARSH_ACC, // sensor, low, Aceleración brusca detectada
    VE_HARSH_BRK, // sensor, low, Frenado brusco detectado
    VE_HARSH_COR, // sensor, low, Giro brusco detectado
    VE_GPSS_LOST, // tracking, low, Señal GPS perdida
    VE_GPSS_REST, // tracking, low, Señal GPS restaurada
    VE_DATA_LOST, // network, low, Conexión red móvil perdida
    VE_DATA_REST, // network, low, Conexión red móvil restaurada
    VE_ADMIN_ACC, // access, info, Acceso de administrador registrado
    VE_DRIVR_ACC, // access, info, Acceso de conductor detectado
    IN_FLAT_TIRE, // mechanical, medium, Ponchadura o daño en neumático
    IN_ENG_ISSUE, // mechanical, high, Falla mecánica en motor o transmisión
}

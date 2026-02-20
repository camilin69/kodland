1. Error CS0234 y CS0246: Falta la referencia a UnityEngine.UI para usar Text. Esto causa que el proyecto no compile.
![Error CS0234 y CS0246](e1.png)

**Solución:** Instalar el paquete uGUI en el package manager.

2. Error lógico en PlayerController.Start(): Destroy(this) destruye el componente PlayerController inmediatamente, haciendo que el script no funcione.
**Error:** `Assets\PlayerController.cs(84,30): error CS1061: 'Bullet' does not contain a definition for 'SetDirection' and no accessible extension method 'SetDirection' accepting a first argument of type 'Bullet' could be found (are you missing a using directive or an assembly reference?)`.
El error es porque en el script Bullet.cs el método se llama setDirection (con minúscula) pero en PlayerController.cs estamos llamando SetDirection (con mayúscula). C# es sensible a mayúsculas/minúsculas.

**Solución:** Modificar la línea 84 del PlayerController. Antes `bulletScript.SetDirection(transform.forward);`, después bulletScript.setDirection(transform.forward);`

3. Al ejecutar el programa en Unity, aparece el error:

```bash
UnassignedReferenceException: The variable bullet of PlayerController has not been assigned.
You probably need to assign the bullet variable of the PlayerController script in the inspector. Parameter name: data
UnityEngine.Object+MarshalledUnityObject.TryThrowEditorNullExceptionObject (UnityEngine.Object unityObj, System.String parameterName) (at <31f3cd5c2a074982a9d5664e7709cac1>:0)
UnityEngine.Bindings.ThrowHelper.ThrowArgumentNullException (System.Object obj, System.String parameterName) (at <31f3cd5c2a074982a9d5664e7709cac1>:0)
UnityEngine.Object.Internal_InstantiateSingle (UnityEngine.Object data, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot) (at <31f3cd5c2a074982a9d5664e7709cac1>:0)
UnityEngine.Object.Instantiate (UnityEngine.Object original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation) (at <31f3cd5c2a074982a9d5664e7709cac1>:0)
UnityEngine.Object.Instantiate[T] (T original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation) (at <31f3cd5c2a074982a9d5664e7709cac1>:0)
PlayerController.Update () (at Assets/PlayerController.cs:80)
```
Esto indica que las referencias en el Inspector no están asignadas. Esto es común cuando se importa un proyecto o se crean scripts nuevos.

**Solución:** 
* Asignar referencias: Seleccionar el jugador en la jerarquía de Unity:
![Jerarquía de Unity](e3-1.png)
* Dentro del player controller se necesitan llenar los campos.
![Player Controller Script](e3-2.png)

4. Al iniciar el programa aparece la pantalla de "YOU LOST". En el método start se está diciendo que destruya el jugador con `Destroy(this)`, y se está cambiando la salud a 0.
**Solución:** En el PlayerController dentro del contructor se está destruyendo el personaje con `Destroy(this)`. Para la variable health, la inicializamos como float `public float health = 100f;`, lo asignamos como 100% de vida.

5. PlayerController - ChangeHealth no verifica correctamente la salud: No maneja adecuadamente la reducción de salud

6. Configuración correcta del Terrain:
* Paso 1: Verificar el Terrain Collider
    * Material: Puedes dejarlo en "None (Physics Material)" por ahora

    * Terrain Data: Debe tener asignado un Terrain Data (el tuyo dice "New Terrain", está bien)

    * Enable Tree Colliders: Puedes mantenerlo desmarcado si no tienes árboles

* Paso 2: Crear la capa "Ground"
    * Ve a Edit → Project Settings → Tags and Layers
    * En Layers, busca un espacio vacío (por ejemplo, Layer 8)
    * Escribe "Ground" en ese espacio

* Paso 3: Asignar la capa al Terrain
    * Selecciona el Terrain
    * En la parte superior del Inspector, en Layer, selecciona "Ground" (si no aparece, selecciona "Add Layer" y agrégalo)

* Paso 4: Configurar el PlayerController
En el PlayerController, necesitas asignar la capa Ground. En el Inspector del PlayerController, En el campo "Ground Layer", selecciona "Ground"

6. PlayerController - Falta movimiento del personaje y control de cámara: No hay código para mover al jugador

7. Bullet - No se destruye al colisionar: Falta implementar la destrucción del proyectil y enemigo

Las balas pueden no tener Collider o Rigidbody, Los enemigos no tienen la etiqueta "Enemy",
**Solución**: 
Componentes necesarios en la bala:
* Transform (ya lo tiene)
* Mesh Filter / Mesh Renderer (para ver la bala)
* Collider (preferiblemente Sphere Collider)
* Rigidbody (opcional pero recomendado)
* Bullet script
![Componentes de la bala](e7.png)
Cada enemigo debe tener:
* Tag: "Enemy" (exactamente así, con mayúscula)
* Collider (puede ser Box Collider, Capsule, etc.)
* Layer: Default o Enemy (pero la tag es lo más importante)

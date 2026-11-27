using UnityEngine;
using System.Collections;

public class PerlinTest : MonoBehaviour {
// Create a texture and fill it with Perlin noise.
	// Try varying the xOrg, yOrg and scale values in the inspector
	// while in Play mode to see the effect they have on the noise.
	
	// Width and height of the texture in pixels.
	public int pixWidth = 512;
	public int pixHeight = 512;
	
	// The origin of the sampled area in the plane.
	public float xOrg;
	public float yOrg;
	
	// The number of cycles of the basic noise pattern that are repeated
	// over the width and height of the texture.
	public float scale = 1.0f;
	
	
	private Texture2D noiseTex;
	private Color[] pix;// = new Color[];
	
	
	void Start () {
		// Set up the texture and a Color array to hold pixels during processing.
		noiseTex = new Texture2D(pixWidth, pixHeight);
		pix = new Color[noiseTex.width * noiseTex.height];
		renderer.material.mainTexture = noiseTex;
	}
	
	
	void CalcNoise() {
		// For each pixel in the texture...
		for (var y = 0.0; y < noiseTex.height; y++) {
			for (var x = 0.0; x < noiseTex.width; x++) {
				// Get a sample from the corresponding position in the noise plane
				// and create a greyscale pixel from it.
				var xCoord = (float)(xOrg + x / noiseTex.width * scale);
				var yCoord = (float)(yOrg + y / noiseTex.height * scale);
				var sample = (float)(Mathf.PerlinNoise(xCoord, yCoord));
				pix[(int)(y * noiseTex.width + x)] = new Color(sample, sample, sample);
			}
		}
		
		// Copy the pixel data to the texture and load it into the GPU.
		noiseTex.SetPixels(pix);
		noiseTex.Apply();
	}
	
	
	void Update () {
		CalcNoise();
	}
}
	/*
//Although the noise plane is two-dimensional, it is easy to use just a single one-dimensional line through the pattern, say for animation effects.
	// "Bobbing" animation from 1D Perlin noise.
	
	// Range over which height varies.
	var heightScale = 1.0;
	
	// Distance covered per second along X axis of Perlin plane.
	var xScale = 1.0;
	
	
	function Update () {
		var height = heightScale * Mathf.PerlinNoise(Time.time * xScale, 0.0);
		var pos = transform.position;
		pos.y = height;
		transform.position = pos;
	}

	*/
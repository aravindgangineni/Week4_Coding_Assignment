for (let i = 2; i <= 10; i++) {
    console.log(`Table of ${i}:`);
    for (let j = 1; j <= 10; j++) {
        console.log(`${i} x ${j} = ${i * j}`);
    }
    console.log("-----------");
}
document.getElementById(h2).innerHTML("Multiplication Tables from 2 to 10")